using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Queries.GetMarketingPosts;

public record GetMarketingPostsQuery : IRequest<Result<GetMarketingPostsResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public string? Status { get; init; }
    public string? Platform { get; init; }
    public Guid? MarketingCampaignId { get; init; }
    public string? SortBy { get; init; } = "ScheduledDate";
    public bool SortDescending { get; init; } = true;
}

public record GetMarketingPostsResponse
{
    public List<MarketingPostDto> Posts { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

public record MarketingPostDto
{
    public Guid Id { get; init; }
    public string Content { get; init; } = string.Empty;
    public string Platform { get; init; } = string.Empty;
    public DateTime? ScheduledDate { get; init; }
    public DateTime? PublishedDate { get; init; }
    public string Status { get; init; } = string.Empty;
    public Guid MarketingCampaignId { get; init; }
    public string MarketingCampaignName { get; init; } = string.Empty;
}
