using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Users.Queries.GetUsers;

public record GetUsersQuery : IRequest<Result<GetUsersResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public UserStatus? Status { get; init; }
    public Guid? OrganizationId { get; init; }
    public Guid? RoleId { get; init; }
    public string? SortBy { get; init; } = "FirstName";
    public bool SortDescending { get; init; } = false;
}

public record GetUsersResponse
{
    public List<UserDto> Users { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

public record UserDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime? LastLoginAt { get; init; }
    public string? ProfilePicture { get; init; }
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;
    public int RoleId { get; init; }
    public string RoleName { get; init; } = string.Empty;
    public int UserOrganizationStatus { get; init; } // Status do UserOrganization
    public string CreatedAt { get; init; } = string.Empty;
    public string? UpdatedAt { get; init; }
}

