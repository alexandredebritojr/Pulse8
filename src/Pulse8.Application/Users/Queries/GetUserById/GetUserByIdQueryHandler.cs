using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Users.Queries.GetUsers;

namespace Pulse8.Application.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetUserByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Result<UserDto>.Failure("User not authenticated.");
        }

        var user = await _context.Users
            .Include(u => u.UserOrganizations)
                .ThenInclude(uo => uo.Organization)
            .Where(u => u.Id == request.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            return Result<UserDto>.Failure("User not found.");
        }

        // Get UserOrganization based on current user's organization or first available
        var organizationId = _currentUserService.OrganizationId;
        var userOrg = organizationId.HasValue
            ? user.UserOrganizations.FirstOrDefault(uo => uo.OrganizationId == organizationId.Value)
            : user.UserOrganizations.FirstOrDefault();

        // Fallback to first if not found
        userOrg ??= user.UserOrganizations.FirstOrDefault();

        if (userOrg == null)
        {
            return Result<UserDto>.Failure("User organization not found.");
        }

        // Check if user has access to this organization
        // Admin users might have access to all organizations, but for now we'll check if the user
        // is requesting their own organization or if they're in the same organization
        if (organizationId.HasValue && userOrg.OrganizationId != organizationId.Value)
        {
            // Check if current user is admin or has access to view this user
            // For now, we'll allow if the user exists in any organization the current user has access to
            if (!Guid.TryParse(_currentUserService.UserId, out var currentUserId))
            {
                return Result<UserDto>.Failure("Invalid user ID.");
            }

            var currentUser = await _context.Users
                .Include(u => u.UserOrganizations)
                .Where(u => u.Id == currentUserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentUser == null || !currentUser.UserOrganizations.Any(uo => uo.OrganizationId == organizationId.Value))
            {
                return Result<UserDto>.Failure("Access denied. User not found in your organization.");
            }
        }

        var userDto = new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = user.Phone,
            Document = user.Document,
            Status = user.Status.ToString(), // Convert enum to string
            LastLoginAt = user.LastLoginAt,
            ProfilePicture = user.ProfilePicture,
            OrganizationId = userOrg.OrganizationId,
            OrganizationName = userOrg.Organization?.Name ?? string.Empty,
            RoleId = (int)userOrg.Type,
            RoleName = userOrg.Type.ToString(),
            UserOrganizationStatus = (int)userOrg.Status,
            CreatedAt = DateTime.UtcNow.ToString("O"), // ISO 8601 format
            UpdatedAt = null
        };

        return Result<UserDto>.Success(userDto);
    }
}

