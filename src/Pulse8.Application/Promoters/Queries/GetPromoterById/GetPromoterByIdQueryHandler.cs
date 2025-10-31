using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Promoters.Queries.GetPromoters;

namespace Pulse8.Application.Promoters.Queries.GetPromoterById;

public class GetPromoterByIdQueryHandler : IRequestHandler<GetPromoterByIdQuery, Result<PromoterDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetPromoterByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PromoterDto>> Handle(GetPromoterByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<PromoterDto>.Failure("User not authenticated or organization not found.");
        }

        var promoter = await _context.Promoters
            .Include(ep => ep.User)
            .Include(ep => ep.Event)
            .Include(ep => ep.MarketingCampaign)
            .Where(ep => ep.Id == request.Id && ep.Event.OrganizationId == _currentUserService.OrganizationId)
            .Select(ep => new PromoterDto
            {
                Id = ep.Id,
                PromoterCode = ep.PromoterCode,
                UTMCode = ep.UTMCode,
                CommissionRate = ep.CommissionRate,
                TotalSales = ep.TotalSales,
                TotalCommission = ep.TotalCommission,
                Status = ep.Status,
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
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (promoter == null)
        {
            return Result<PromoterDto>.Failure("Promoter not found.");
        }

        return Result<PromoterDto>.Success(promoter);
    }
}
