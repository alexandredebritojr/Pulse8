using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Queries.GetMarketingCampaigns;

public record GetMarketingCampaignsQuery : IRequest<Result<GetMarketingCampaignsResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? SortBy { get; init; } = "CreatedAt";
    public bool SortDescending { get; init; } = true;
}

public record GetMarketingCampaignsResponse
{
    public List<MarketingCampaignDto> Campaigns { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

public record MarketingCampaignDto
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
}




