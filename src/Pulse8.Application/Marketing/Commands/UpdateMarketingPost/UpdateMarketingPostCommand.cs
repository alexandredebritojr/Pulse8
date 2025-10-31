using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.UpdateMarketingPost;

public record UpdateMarketingPostCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
    public string Content { get; init; } = string.Empty;
    public string Platform { get; init; } = string.Empty;
    public DateTime? ScheduledDate { get; init; }
    public DateTime? PublishedDate { get; init; }
    public string Status { get; init; } = string.Empty;
    public Guid MarketingCampaignId { get; init; }
}
