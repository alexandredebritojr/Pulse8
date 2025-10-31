using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Users.Commands.DeleteUser;

public record DeleteUserCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}

