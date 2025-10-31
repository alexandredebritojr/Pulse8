using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Marketing.Queries.GetAssets;

public class GetAssetsQueryHandler : IRequestHandler<GetAssetsQuery, Result<GetAssetsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAssetsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetAssetsResponse>> Handle(GetAssetsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<GetAssetsResponse>.Failure("User not authenticated or organization not found.");
        }

        var query = _context.MarketingAssets
            .Include(ma => ma.Organization)
            .Include(ma => ma.Event)
            .Where(ma => ma.OrganizationId == _currentUserService.OrganizationId.Value);

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(ma => ma.Name.Contains(request.SearchTerm) || 
                                   ma.Description.Contains(request.SearchTerm));
        }

        if (!string.IsNullOrEmpty(request.Type))
        {
            query = query.Where(ma => ma.Type == request.Type);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(ma => ma.Name) : query.OrderBy(ma => ma.Name),
            "type" => request.SortDescending ? query.OrderByDescending(ma => ma.Type) : query.OrderBy(ma => ma.Type),
            "filesize" => request.SortDescending ? query.OrderByDescending(ma => ma.FileSize) : query.OrderBy(ma => ma.FileSize),
            _ => request.SortDescending ? query.OrderByDescending(ma => ma.Name) : query.OrderBy(ma => ma.Name)
        };

        // Apply pagination
        var assets = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(ma => new AssetDto
            {
                Id = ma.Id,
                Name = ma.Name,
                Description = ma.Description,
                FilePath = ma.FilePath,
                FileSize = ma.FileSize,
                Type = ma.Type,
                MimeType = ma.MimeType,
                OrganizationId = ma.OrganizationId,
                OrganizationName = ma.Organization.Name,
                EventId = ma.EventId,
                EventName = ma.Event.Name
            })
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetAssetsResponse
        {
            Assets = assets,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };

        return Result<GetAssetsResponse>.Success(response);
    }
}

