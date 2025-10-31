using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Users.Commands.CreateUserOrganization;

public record CreateUserOrganizationCommand : IRequest<Result<Guid>>
{
    public Guid UserId { get; init; }
    public Guid OrganizationId { get; init; }
    public int RoleId { get; init; }
}

