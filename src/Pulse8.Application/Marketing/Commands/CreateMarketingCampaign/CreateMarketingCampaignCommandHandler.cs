using MediatR;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Marketing.Commands.CreateMarketingCampaign;

public class CreateMarketingCampaignCommandHandler : IRequestHandler<CreateMarketingCampaignCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateMarketingCampaignCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateMarketingCampaignCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var organizationId = _currentUserService.OrganizationId.Value;
            var userId = _currentUserService.UserId;

            var campaign = new MarketingCampaign
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                Type = (MarketingCampaignType)Enum.Parse(typeof(MarketingCampaignType), request.Type),
                Status = (MarketingCampaignStatus)Enum.Parse(typeof(MarketingCampaignStatus), request.Status),
                StartDate = DateTime.SpecifyKind(request.StartDate ?? DateTime.UtcNow, DateTimeKind.Utc),
                EndDate = DateTime.SpecifyKind(request.EndDate ?? DateTime.UtcNow.AddDays(30), DateTimeKind.Utc),
                Budget = request.Budget ?? 0,
                CommissionValue = request.CommissionValue ?? 0,
                CommissionRate = request.CommissionRate ?? 0,
                EventId = request.EventId
            };

            _context.MarketingCampaigns.Add(campaign);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(campaign.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Erro ao criar campanha de marketing: {ex.Message}");
        }
    }
}
