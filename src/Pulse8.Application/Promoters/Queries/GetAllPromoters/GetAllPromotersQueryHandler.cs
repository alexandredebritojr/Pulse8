using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Promoters.Queries.GetAllPromoters;

public class GetAllPromotersQueryHandler : IRequestHandler<GetAllPromotersQuery, Result<GetAllPromotersResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAllPromotersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetAllPromotersResponse>> Handle(GetAllPromotersQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetAllPromotersResponse>.Failure("User not authenticated or organization not found.");
        }

        var query = _context.Promoters
            .Include(ep => ep.User)
                .ThenInclude(u => u.UserOrganizations)
            .Include(ep => ep.Event)
            .Include(ep => ep.MarketingCampaign)
            .Where(ep => ep.Event.OrganizationId == _currentUserService.OrganizationId);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(ep => ep.User.FirstName.Contains(request.SearchTerm) || 
                                    ep.User.LastName.Contains(request.SearchTerm) ||
                                    ep.User.Email.Contains(request.SearchTerm) ||
                                    ep.PromoterCode!.Contains(request.SearchTerm));
        }

        if (request.Status.HasValue)
        {
            query = query.Where(ep => ep.Status == request.Status.Value);
        }

        if (request.CampaignId.HasValue)
        {
            query = query.Where(ep => ep.MarketingCampaignId == request.CampaignId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Calculate totals
        var totalSales = await query.SumAsync(ep => ep.TotalSales, cancellationToken);
        var totalCommissions = await query.SumAsync(ep => ep.TotalCommission, cancellationToken);

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "totalsales" => request.SortDescending ? query.OrderByDescending(ep => ep.TotalSales) : query.OrderBy(ep => ep.TotalSales),
            "totalcommission" => request.SortDescending ? query.OrderByDescending(ep => ep.TotalCommission) : query.OrderBy(ep => ep.TotalCommission),
            "commissionrate" => request.SortDescending ? query.OrderByDescending(ep => ep.CommissionRate) : query.OrderBy(ep => ep.CommissionRate),
            "status" => request.SortDescending ? query.OrderByDescending(ep => ep.Status) : query.OrderBy(ep => ep.Status),
            "personname" => request.SortDescending ? query.OrderByDescending(ep => ep.User.FirstName) : query.OrderBy(ep => ep.User.FirstName),
            _ => request.SortDescending ? query.OrderByDescending(ep => ep.TotalSales) : query.OrderBy(ep => ep.TotalSales)
        };

        // Apply pagination
        var promotersData = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        // Map to DTO with UserOrganization status
        var promoters = promotersData.Select(ep =>
        {
            // Buscar o UserOrganization da organização atual
            var userOrganization = ep.User.UserOrganizations
                .FirstOrDefault(uo => uo.OrganizationId == _currentUserService.OrganizationId);

            // Usar o status do UserOrganization se existir, caso contrário usar o status do Promoter
            var status = userOrganization != null 
                ? (PromoterStatus)userOrganization.Status 
                : ep.Status;

            return new PromoterDto
            {
                Id = ep.Id,
                PromoterCode = ep.PromoterCode,
                UTMCode = ep.UTMCode,
                CommissionRate = ep.CommissionRate,
                TotalSales = ep.TotalSales,
                TotalCommission = ep.TotalCommission,
                Status = status,
                EventId = ep.EventId,
                EventName = ep.Event.Name,
                UserId = ep.UserId,
                UserName = ep.User.FirstName + " " + ep.User.LastName,
                UserEmail = ep.User.Email,
                UserPhone = ep.User.Phone,
                CampaignId = ep.MarketingCampaignId,
                CampaignName = ep.MarketingCampaign != null ? ep.MarketingCampaign.Name : null,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                CreatedBy = null,
                UpdatedBy = null
            };
        }).ToList();

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetAllPromotersResponse
        {
            Promoters = promoters,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages,
            TotalSales = totalSales,
            TotalCommissions = totalCommissions
        };

        return Result<GetAllPromotersResponse>.Success(response);
    }
}
