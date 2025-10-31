using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.DeleteMarketingPost;

public class DeleteMarketingPostCommandHandler : IRequestHandler<DeleteMarketingPostCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteMarketingPostCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeleteMarketingPostCommand request, CancellationToken cancellationToken)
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

        _context.MarketingPosts.Remove(marketingPost);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(marketingPost.Id);
    }
}
