using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Organizations.Queries.GetOrganizations;

public class GetOrganizationsQueryHandler : IRequestHandler<GetOrganizationsQuery, Result<GetOrganizationsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetOrganizationsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetOrganizationsResponse>> Handle(GetOrganizationsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Organizations.AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(o => o.Name.Contains(request.SearchTerm) || 
                                   o.Cnpj.Contains(request.SearchTerm) ||
                                   o.Email.Contains(request.SearchTerm));
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(o => o.IsActive == request.IsActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(o => o.Name) : query.OrderBy(o => o.Name),
            "cnpj" => request.SortDescending ? query.OrderByDescending(o => o.Cnpj) : query.OrderBy(o => o.Cnpj),
            "city" => request.SortDescending ? query.OrderByDescending(o => o.City) : query.OrderBy(o => o.City),
            _ => request.SortDescending ? query.OrderByDescending(o => o.Name) : query.OrderBy(o => o.Name)
        };

        // Apply pagination
        var organizations = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(o => new GetOrganizationById.OrganizationDto
            {
                Id = o.Id,
                Name = o.Name,
                Cnpj = o.Cnpj,
                Address = o.Address,
                City = o.City,
                State = o.State,
                Phone = o.Phone,
                Email = o.Email,
                IsActive = o.IsActive
            })
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetOrganizationsResponse
        {
            Organizations = organizations,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };

        return Result<GetOrganizationsResponse>.Success(response);
    }
}
