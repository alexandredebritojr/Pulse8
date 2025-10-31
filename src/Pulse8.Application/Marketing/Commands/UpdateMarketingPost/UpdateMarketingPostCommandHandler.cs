using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Marketing.Commands.UpdateMarketingPost;

public class UpdateMarketingPostCommandHandler : IRequestHandler<UpdateMarketingPostCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateMarketingPostCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateMarketingPostCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var marketingPost = await _context.MarketingPosts
            .Include(mp => mp.MarketingCampaign)
                .ThenInclude(mc => mc.Event)
            .FirstOrDefaultAsync(mp => mp.Id == request.Id && 
                                     mp.MarketingCampaign.Event.OrganizationId == _currentUserService.OrganizationId.Value, 
                                 cancellationToken);

        if (marketingPost == null)
        {
            return Result<Guid>.Failure("Marketing post not found.");
        }

        marketingPost.Content = request.Content;
        marketingPost.Platform = request.Platform;
        marketingPost.ScheduledDate = request.ScheduledDate;
        marketingPost.PublishedDate = request.PublishedDate;
        marketingPost.MarketingCampaignId = request.MarketingCampaignId;

        if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<MarketingPostStatus>(request.Status, out var status))
        {
            marketingPost.Status = status;
        }

        _context.MarketingPosts.Update(marketingPost);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(marketingPost.Id);
    }
}
