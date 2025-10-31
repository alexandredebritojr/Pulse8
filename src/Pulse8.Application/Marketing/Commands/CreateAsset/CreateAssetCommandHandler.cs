using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Marketing.Commands.CreateAsset;

public class CreateAssetCommandHandler : IRequestHandler<CreateAssetCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateAssetCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateAssetCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        // Verificar se a organização existe
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == request.OrganizationId, cancellationToken);

        if (organization == null)
        {
            return Result<Guid>.Failure("Organization not found.");
        }

        var asset = new MarketingAsset
        {
            Name = request.Name,
            Description = request.Description,
            FilePath = request.FilePath,
            FileSize = request.FileSize,
            Type = request.Type,
            MimeType = request.ContentType,
            OrganizationId = request.OrganizationId,
            EventId = request.EventId
        };

        _context.MarketingAssets.Add(asset);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(asset.Id);
    }
}

