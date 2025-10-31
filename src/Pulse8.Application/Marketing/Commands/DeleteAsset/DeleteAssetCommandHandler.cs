using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.DeleteAsset;

public class DeleteAssetCommandHandler : IRequestHandler<DeleteAssetCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteAssetCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeleteAssetCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var asset = await _context.MarketingAssets
            .FirstOrDefaultAsync(ma => ma.Id == request.Id && 
                                    ma.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (asset == null)
        {
            return Result<Guid>.Failure("Marketing asset not found.");
        }

        // Verificar se o ativo está sendo usado em algum evento
        var isUsedInEvents = await _context.Events
            .AnyAsync(e => (e.ImageUrl == asset.FilePath || e.BannerUrl == asset.FilePath) && 
                          e.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (isUsedInEvents)
        {
            return Result<Guid>.Failure("Não é possível excluir um ativo que está sendo usado em eventos.");
        }

        // Hard delete - remove the asset from the database
        _context.MarketingAssets.Remove(asset);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(asset.Id);
    }
}

