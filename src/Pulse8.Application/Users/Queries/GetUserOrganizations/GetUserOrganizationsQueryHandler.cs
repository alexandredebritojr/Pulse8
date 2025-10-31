using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Users.Queries.GetUserOrganizations;

public class GetUserOrganizationsQueryHandler : IRequestHandler<GetUserOrganizationsQuery, Result<GetUserOrganizationsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetUserOrganizationsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetUserOrganizationsResponse>> Handle(GetUserOrganizationsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Result<GetUserOrganizationsResponse>.Failure("User not authenticated.");
        }

        var query = _context.UserOrganizations
            .Include(uo => uo.User)
            .Include(uo => uo.Organization)
            .AsQueryable();

        // Apply filters
        if (request.UserId.HasValue)
        {
            query = query.Where(uo => uo.UserId == request.UserId.Value);
        }

        if (request.OrganizationId.HasValue)
        {
            query = query.Where(uo => uo.OrganizationId == request.OrganizationId.Value);
        }

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(uo => uo.User.FirstName.Contains(request.SearchTerm) || 
                                    uo.User.LastName.Contains(request.SearchTerm) ||
                                    uo.User.Email.Contains(request.SearchTerm) ||
                                    uo.Organization.Name.Contains(request.SearchTerm));
        }

        if (request.Status.HasValue)
        {
            query = query.Where(uo => uo.Status == request.Status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "username" => request.SortDescending ? query.OrderByDescending(uo => uo.User.FirstName) : query.OrderBy(uo => uo.User.FirstName),
            "organizationname" => request.SortDescending ? query.OrderByDescending(uo => uo.Organization.Name) : query.OrderBy(uo => uo.Organization.Name),
            "rolename" => request.SortDescending ? query.OrderByDescending(uo => uo.Type) : query.OrderBy(uo => uo.Type),
            "status" => request.SortDescending ? query.OrderByDescending(uo => uo.Status) : query.OrderBy(uo => uo.Status),
            _ => request.SortDescending ? query.OrderByDescending(uo => uo.Type) : query.OrderBy(uo => uo.Type)
        };

        // Apply pagination
        var userOrganizations = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(uo => new UserOrganizationDto
            {
                Id = uo.Id,
                UserId = uo.UserId,
                UserName = uo.User.FirstName + " " + uo.User.LastName,
                UserEmail = uo.User.Email,
                OrganizationId = uo.OrganizationId,
                OrganizationName = uo.Organization.Name,
                RoleId = (int)uo.Type, // Convert Type to int
                RoleName = uo.Type.ToString(),
                Status = uo.Status
            })
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetUserOrganizationsResponse
        {
            UserOrganizations = userOrganizations,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };

        return Result<GetUserOrganizationsResponse>.Success(response);
    }
}

