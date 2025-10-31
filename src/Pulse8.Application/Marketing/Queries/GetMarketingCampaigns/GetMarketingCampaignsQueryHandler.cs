using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Marketing.Queries.GetMarketingCampaigns;

public class GetMarketingCampaignsQueryHandler : IRequestHandler<GetMarketingCampaignsQuery, Result<GetMarketingCampaignsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMarketingCampaignsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetMarketingCampaignsResponse>> Handle(GetMarketingCampaignsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var organizationId = _currentUserService.OrganizationId.Value;

            var query = _context.MarketingCampaigns
                .Include(mc => mc.Event)
                .Where(mc => mc.Event.OrganizationId == organizationId);

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.ToLower();
                query = query.Where(mc => 
                    EF.Functions.Like(mc.Name.ToLower(), $"%{searchTerm}%") ||
                    EF.Functions.Like(mc.Description.ToLower(), $"%{searchTerm}%"));
            }

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                if (Enum.TryParse<MarketingCampaignStatus>(request.Status, out var status))
                {
                    query = query.Where(mc => mc.Status == status);
                }
            }

            // Apply type filter
            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                if (Enum.TryParse<MarketingCampaignType>(request.Type, out var type))
                {
                    query = query.Where(mc => mc.Type == type);
                }
            }

            // Apply sorting
            query = request.SortBy?.ToLower() switch
            {
                "name" => request.SortDescending ? query.OrderByDescending(mc => mc.Name) : query.OrderBy(mc => mc.Name),
                "status" => request.SortDescending ? query.OrderByDescending(mc => mc.Status) : query.OrderBy(mc => mc.Status),
                "type" => request.SortDescending ? query.OrderByDescending(mc => mc.Type) : query.OrderBy(mc => mc.Type),
                "startdate" => request.SortDescending ? query.OrderByDescending(mc => mc.StartDate) : query.OrderBy(mc => mc.StartDate),
                "budget" => request.SortDescending ? query.OrderByDescending(mc => mc.Budget) : query.OrderBy(mc => mc.Budget),
                _ => request.SortDescending ? query.OrderByDescending(mc => mc.Name) : query.OrderBy(mc => mc.Name)
            };

            var totalCount = await query.CountAsync(cancellationToken);

            var campaigns = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(mc => new MarketingCampaignDto
                {
                    Id = mc.Id,
                    Name = mc.Name,
                    Description = mc.Description,
                    Type = mc.Type.ToString(),
                    Status = mc.Status.ToString(),
                    StartDate = mc.StartDate,
                    EndDate = mc.EndDate,
                    Budget = mc.Budget,
                    CommissionValue = mc.CommissionValue,
                    CommissionRate = mc.CommissionRate,
                    EventId = mc.EventId,
                    EventName = mc.Event.Name
                })
                .ToListAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var response = new GetMarketingCampaignsResponse
            {
                Campaigns = campaigns,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };

            return Result<GetMarketingCampaignsResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<GetMarketingCampaignsResponse>.Failure($"Erro ao buscar campanhas de marketing: {ex.Message}");
        }
    }
}

