using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Marketing.Commands.CreateMarketingPost;

public class CreateMarketingPostCommandHandler : IRequestHandler<CreateMarketingPostCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateMarketingPostCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateMarketingPostCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        // Verificar se a campanha de marketing existe
        var campaign = await _context.MarketingCampaigns
            .Include(mc => mc.Event)
            .FirstOrDefaultAsync(mc => mc.Id == request.MarketingCampaignId && 
                                     mc.Event.OrganizationId == _currentUserService.OrganizationId.Value, 
                                 cancellationToken);

        if (campaign == null)
        {
            return Result<Guid>.Failure("Marketing campaign not found.");
        }

        var marketingPost = new MarketingPost
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            Platform = request.Platform,
            ScheduledDate = request.ScheduledDate,
            Status = Enum.TryParse<MarketingPostStatus>(request.Status, out var status) ? status : MarketingPostStatus.Draft,
            MarketingCampaignId = request.MarketingCampaignId
        };

        _context.MarketingPosts.Add(marketingPost);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(marketingPost.Id);
    }
}
