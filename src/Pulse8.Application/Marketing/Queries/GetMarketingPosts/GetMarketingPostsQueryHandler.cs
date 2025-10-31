using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Marketing.Queries.GetMarketingPosts;

public class GetMarketingPostsQueryHandler : IRequestHandler<GetMarketingPostsQuery, Result<GetMarketingPostsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMarketingPostsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetMarketingPostsResponse>> Handle(GetMarketingPostsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetMarketingPostsResponse>.Failure("User not authenticated or organization not found.");
        }

        var query = _context.MarketingPosts
            .Include(mp => mp.MarketingCampaign)
                .ThenInclude(mc => mc.Event)
            .Where(mp => mp.MarketingCampaign.Event.OrganizationId == _currentUserService.OrganizationId.Value);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(mp => 
                EF.Functions.Like(mp.Content.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(mp.Platform.ToLower(), $"%{searchTerm}%"));
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            if (Enum.TryParse<MarketingPostStatus>(request.Status, out var status))
            {
                query = query.Where(mp => mp.Status == status);
            }
        }

        if (!string.IsNullOrEmpty(request.Platform))
        {
            query = query.Where(mp => mp.Platform == request.Platform);
        }

        if (request.MarketingCampaignId.HasValue)
        {
            query = query.Where(mp => mp.MarketingCampaignId == request.MarketingCampaignId.Value);
        }

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "content" => request.SortDescending ? query.OrderByDescending(mp => mp.Content) : query.OrderBy(mp => mp.Content),
            "platform" => request.SortDescending ? query.OrderByDescending(mp => mp.Platform) : query.OrderBy(mp => mp.Platform),
            "status" => request.SortDescending ? query.OrderByDescending(mp => mp.Status) : query.OrderBy(mp => mp.Status),
            "scheduleddate" => request.SortDescending ? query.OrderByDescending(mp => mp.ScheduledDate) : query.OrderBy(mp => mp.ScheduledDate),
            "publisheddate" => request.SortDescending ? query.OrderByDescending(mp => mp.PublishedDate) : query.OrderBy(mp => mp.PublishedDate),
            _ => request.SortDescending ? query.OrderByDescending(mp => mp.ScheduledDate) : query.OrderBy(mp => mp.ScheduledDate)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var posts = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(mp => new MarketingPostDto
            {
                Id = mp.Id,
                Content = mp.Content,
                Platform = mp.Platform,
                ScheduledDate = mp.ScheduledDate,
                PublishedDate = mp.PublishedDate,
                Status = mp.Status.ToString(),
                MarketingCampaignId = mp.MarketingCampaignId,
                MarketingCampaignName = mp.MarketingCampaign.Name
            })
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetMarketingPostsResponse
        {
            Posts = posts,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };

        return Result<GetMarketingPostsResponse>.Success(response);
    }
}
