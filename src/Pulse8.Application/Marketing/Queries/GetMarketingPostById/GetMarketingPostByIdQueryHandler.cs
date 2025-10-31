using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Marketing.Queries.GetMarketingPosts;

namespace Pulse8.Application.Marketing.Queries.GetMarketingPostById;

public class GetMarketingPostByIdQueryHandler : IRequestHandler<GetMarketingPostByIdQuery, Result<MarketingPostDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetMarketingPostByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<MarketingPostDto>> Handle(GetMarketingPostByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<MarketingPostDto>.Failure("User not authenticated or organization not found.");
        }

        var marketingPost = await _context.MarketingPosts
            .Include(mp => mp.MarketingCampaign)
                .ThenInclude(mc => mc.Event)
            .Where(mp => mp.Id == request.Id && 
                        mp.MarketingCampaign.Event.OrganizationId == _currentUserService.OrganizationId.Value)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (marketingPost == null)
        {
            return Result<MarketingPostDto>.Failure("Marketing post not found.");
        }

        return Result<MarketingPostDto>.Success(marketingPost);
    }
}
