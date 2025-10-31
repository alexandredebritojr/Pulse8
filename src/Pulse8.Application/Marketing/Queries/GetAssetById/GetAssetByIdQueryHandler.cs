using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Queries.GetAssetById;

public class GetAssetByIdQueryHandler : IRequestHandler<GetAssetByIdQuery, Result<GetAssetByIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetAssetByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetAssetByIdResponse>> Handle(GetAssetByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var asset = await _context.MarketingAssets
                .Include(a => a.Organization)
                .Include(a => a.Event)
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (asset == null)
            {
                return Result<GetAssetByIdResponse>.Failure("Ativo de marketing não encontrado");
            }

            var response = new GetAssetByIdResponse
            {
                Id = asset.Id,
                Name = asset.Name,
                Description = asset.Description ?? string.Empty,
                FilePath = asset.FilePath,
                FileSize = asset.FileSize,
                Type = asset.Type,
                MimeType = asset.MimeType,
                OrganizationId = asset.OrganizationId,
                OrganizationName = asset.Organization.Name,
                EventId = asset.EventId,
                EventName = asset.Event.Name
            };

            return Result<GetAssetByIdResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<GetAssetByIdResponse>.Failure($"Erro ao buscar ativo de marketing: {ex.Message}");
        }
    }
}
