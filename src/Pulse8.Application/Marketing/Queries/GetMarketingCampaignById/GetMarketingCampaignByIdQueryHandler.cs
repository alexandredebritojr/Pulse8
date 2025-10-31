using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Queries.GetMarketingCampaignById;

public class GetMarketingCampaignByIdQueryHandler : IRequestHandler<GetMarketingCampaignByIdQuery, Result<GetMarketingCampaignByIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetMarketingCampaignByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetMarketingCampaignByIdResponse>> Handle(GetMarketingCampaignByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var campaign = await _context.MarketingCampaigns
                .Include(mc => mc.Event)
                .FirstOrDefaultAsync(mc => mc.Id == request.Id, cancellationToken);

            if (campaign == null)
            {
                return Result<GetMarketingCampaignByIdResponse>.Failure("Campanha de marketing não encontrada");
            }

            var response = new GetMarketingCampaignByIdResponse
            {
                Id = campaign.Id,
                Name = campaign.Name,
                Description = campaign.Description,
                Type = campaign.Type.ToString(),
                Status = campaign.Status.ToString(),
                StartDate = campaign.StartDate,
                EndDate = campaign.EndDate,
                Budget = campaign.Budget,
                CommissionValue = campaign.CommissionValue,
                CommissionRate = campaign.CommissionRate,
                EventId = campaign.EventId,
                EventName = campaign.Event.Name
            };

            return Result<GetMarketingCampaignByIdResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<GetMarketingCampaignByIdResponse>.Failure($"Erro ao buscar campanha de marketing: {ex.Message}");
        }
    }
}

