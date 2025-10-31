using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Marketing.Commands.UpdateMarketingCampaign;

public class UpdateMarketingCampaignCommandHandler : IRequestHandler<UpdateMarketingCampaignCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateMarketingCampaignCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateMarketingCampaignCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var organizationId = _currentUserService.OrganizationId.Value;
            var userId = _currentUserService.UserId;

            var campaign = await _context.MarketingCampaigns
                .Include(mc => mc.Event)
                .FirstOrDefaultAsync(mc => mc.Id == request.Id && 
                                         mc.Event.OrganizationId == organizationId, cancellationToken);

            if (campaign == null)
            {
                return Result<Guid>.Failure("Campanha de marketing não encontrada");
            }

            campaign.Name = request.Name;
            campaign.Description = request.Description;
            
            // Converter string para enum
            if (Enum.TryParse<MarketingCampaignType>(request.Type, out var campaignType))
            {
                campaign.Type = campaignType;
            }
            else
            {
                return Result<Guid>.Failure($"Tipo de campanha inválido: {request.Type}");
            }
            
            if (Enum.TryParse<MarketingCampaignStatus>(request.Status, out var campaignStatus))
            {
                campaign.Status = campaignStatus;
            }
            else
            {
                return Result<Guid>.Failure($"Status de campanha inválido: {request.Status}");
            }
            
            if (request.StartDate.HasValue)
            {
                campaign.StartDate = DateTime.SpecifyKind(request.StartDate.Value, DateTimeKind.Utc);
            }
            
            if (request.EndDate.HasValue)
            {
                campaign.EndDate = DateTime.SpecifyKind(request.EndDate.Value, DateTimeKind.Utc);
            }
            
            if (request.Budget.HasValue)
            {
                campaign.Budget = request.Budget.Value;
            }
            
            if (request.CommissionValue.HasValue)
            {
                campaign.CommissionValue = request.CommissionValue.Value;
            }
            
            if (request.CommissionRate.HasValue)
            {
                campaign.CommissionRate = request.CommissionRate.Value;
            }
            
            campaign.EventId = request.EventId;

            _context.MarketingCampaigns.Update(campaign);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(campaign.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Erro ao atualizar campanha de marketing: {ex.Message}");
        }
    }
}
