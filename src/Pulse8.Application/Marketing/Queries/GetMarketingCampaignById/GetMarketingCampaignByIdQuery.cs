using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Queries.GetMarketingCampaignById;

public record GetMarketingCampaignByIdQuery : IRequest<Result<GetMarketingCampaignByIdResponse>>
{
    public Guid Id { get; init; }
}

public record GetMarketingCampaignByIdResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public decimal Budget { get; init; }
    public decimal CommissionValue { get; init; }
    public decimal CommissionRate { get; init; }
    public Guid EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string? CreatedBy { get; init; }
    public string? UpdatedBy { get; init; }
}



