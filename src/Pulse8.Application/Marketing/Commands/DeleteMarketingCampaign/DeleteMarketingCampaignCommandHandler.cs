using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.DeleteMarketingCampaign;

public class DeleteMarketingCampaignCommandHandler : IRequestHandler<DeleteMarketingCampaignCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteMarketingCampaignCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeleteMarketingCampaignCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var organizationId = _currentUserService.OrganizationId.Value;

            var campaign = await _context.MarketingCampaigns
                .Include(mc => mc.Event)
                .Include(mc => mc.Promoters)
                .Include(mc => mc.MarketingPosts)
                .FirstOrDefaultAsync(mc => mc.Id == request.Id && 
                                         mc.Event.OrganizationId == organizationId, cancellationToken);

            if (campaign == null)
            {
                return Result<Guid>.Failure("Campanha de marketing não encontrada");
            }

            // Primeiro, remover os relacionamentos que podem impedir a exclusão
            foreach (var promoter in campaign.Promoters)
            {
                promoter.MarketingCampaignId = null;
                promoter.MarketingCampaign = null;
            }

            // Excluir a campanha da base de dados
            _context.MarketingCampaigns.Remove(campaign);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(campaign.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Erro ao excluir campanha de marketing: {ex.Message}");
        }
    }
}
