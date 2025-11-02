using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Users.Queries.GetUsers;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<GetUsersResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetUsersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetUsersResponse>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Result<GetUsersResponse>.Failure("User not authenticated.");
        }

        var query = _context.Users
            .Include(u => u.UserOrganizations)
                .ThenInclude(uo => uo.Organization)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(u => u.FirstName.Contains(request.SearchTerm) || 
                                   u.LastName.Contains(request.SearchTerm) ||
                                   u.Email.Contains(request.SearchTerm));
        }

        if (request.Status.HasValue)
        {
            query = query.Where(u => u.Status == request.Status.Value);
        }

        if (request.OrganizationId.HasValue)
        {
            query = query.Where(u => u.UserOrganizations.Any(uo => uo.OrganizationId == request.OrganizationId.Value));
        }

        // RoleId filter removed - using Type instead
        if (request.RoleId.HasValue)
        {
            // Convert RoleId to Type if needed, or remove this filter entirely
            // query = query.Where(u => u.UserOrganizations.Any(uo => uo.Type == (UserOrganizationType)request.RoleId.Value));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = request.SortBy?.ToLower() switch
        {
            "firstname" => request.SortDescending ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName),
            "lastname" => request.SortDescending ? query.OrderByDescending(u => u.LastName) : query.OrderBy(u => u.LastName),
            "email" => request.SortDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
            _ => request.SortDescending ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName)
        };

        // Apply pagination
        var usersData = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        // Map to DTOs, finding the correct UserOrganization based on OrganizationId filter
        var users = usersData.Select(u =>
        {
            // If OrganizationId filter is specified, find that specific UserOrganization
            // Otherwise, use the first one
            var userOrg = request.OrganizationId.HasValue
                ? u.UserOrganizations.FirstOrDefault(uo => uo.OrganizationId == request.OrganizationId.Value)
                : u.UserOrganizations.FirstOrDefault();

            // Fallback to first if not found
            userOrg ??= u.UserOrganizations.FirstOrDefault();

            return new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Phone = u.Phone,
                Document = u.Document,
                Status = u.Status.ToString(), // Convert enum to string
                LastLoginAt = u.LastLoginAt,
                ProfilePicture = u.ProfilePicture,
                OrganizationId = userOrg?.OrganizationId ?? Guid.Empty,
                OrganizationName = userOrg?.Organization?.Name ?? string.Empty,
                RoleId = userOrg != null ? (int)userOrg.Type : 0, // Type do UserOrganization
                RoleName = userOrg?.Type.ToString() ?? string.Empty,
                UserOrganizationStatus = userOrg != null ? (int)userOrg.Status : 0, // Status do UserOrganization
                CreatedAt = DateTime.UtcNow.ToString("O"), // ISO 8601 format
                UpdatedAt = null
            };
        }).ToList();

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new GetUsersResponse
        {
            Users = users,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };

        return Result<GetUsersResponse>.Success(response);
    }
}

