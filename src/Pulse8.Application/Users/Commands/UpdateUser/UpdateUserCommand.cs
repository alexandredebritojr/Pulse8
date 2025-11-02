using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Users.Commands.UpdateUser;

public record UpdateUserCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
    public string? ProfilePicture { get; init; }
    public UserStatus? Status { get; init; }
    public Guid OrganizationId { get; init; }
    public int RoleId { get; init; }
    public int StatusUserOrganization { get; init; } = (int)UserOrganizationStatus.Active;
}

