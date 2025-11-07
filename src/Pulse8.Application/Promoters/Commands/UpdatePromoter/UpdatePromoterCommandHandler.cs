using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Promoters.Commands.UpdatePromoter;

public class UpdatePromoterCommandHandler : IRequestHandler<UpdatePromoterCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdatePromoterCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdatePromoterCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var promoter = await _context.Promoters
            .FirstOrDefaultAsync(ep => ep.Id == request.Id, cancellationToken);

        if (promoter == null)
        {
            return Result<Guid>.Failure("Promoter not found.");
        }

        // Verificar se a campanha existe (se fornecida)
        if (request.CampaignId.HasValue)
        {
            var campaign = await _context.MarketingCampaigns
                .FirstOrDefaultAsync(c => c.Id == request.CampaignId.Value && 
                                        c.EventId == promoter.EventId, cancellationToken);

            if (campaign == null)
            {
                return Result<Guid>.Failure("Marketing campaign not found.");
            }
        }

        promoter.PromoterCode = request.PromoterCode;
        promoter.UTMCode = request.UTMCode;
        promoter.CommissionRate = request.CommissionRate;
        if (request.TotalSales.HasValue)
        {
            promoter.TotalSales = request.TotalSales.Value;
        }
        promoter.Status = request.Status;
        promoter.MarketingCampaignId = request.CampaignId;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(promoter.Id);
    }
}

