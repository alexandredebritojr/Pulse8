using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Commands.UpdateAsset;

public class UpdateAssetCommandHandler : IRequestHandler<UpdateAssetCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateAssetCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateAssetCommand request, CancellationToken cancellationToken)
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

        // Verificar se a organização existe
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == request.OrganizationId, cancellationToken);

        if (organization == null)
        {
            return Result<Guid>.Failure("Organization not found.");
        }

        asset.Name = request.Name;
        asset.Description = request.Description;
        asset.FilePath = request.FilePath;
        asset.FileSize = request.FileSize;
        asset.Type = request.Type;
        asset.MimeType = request.MimeType;
        asset.OrganizationId = request.OrganizationId;
        asset.EventId = request.EventId;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(asset.Id);
    }
}

