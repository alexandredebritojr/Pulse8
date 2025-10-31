using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.UpdateMarketingCampaign;

public record UpdateMarketingCampaignCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Status { get; init; } = "Active";
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public decimal? Budget { get; init; }
    public decimal? CommissionValue { get; init; }
    public decimal? CommissionRate { get; init; }
    public Guid EventId { get; init; }
}




