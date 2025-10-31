using Pulse8.Domain.Entities;

namespace Pulse8.Application.Users.Queries.GetUserOrganizations;

public record GetUserOrganizationsResponse
{
    public List<UserOrganizationDto> UserOrganizations { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

public record UserOrganizationDto
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string UserEmail { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;
    public int RoleId { get; init; }
    public string RoleName { get; init; } = string.Empty;
    public UserOrganizationStatus Status { get; init; }
}
