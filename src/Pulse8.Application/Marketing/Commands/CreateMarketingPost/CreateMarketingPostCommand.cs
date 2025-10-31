using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.CreateMarketingPost;

public record CreateMarketingPostCommand : IRequest<Result<Guid>>
{
    public string Content { get; init; } = string.Empty;
    public string Platform { get; init; } = string.Empty;
    public DateTime? ScheduledDate { get; init; }
    public string Status { get; init; } = "Draft";
    public Guid MarketingCampaignId { get; init; }
}
