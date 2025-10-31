using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Guests.Commands.DeleteGuest;

public record DeleteGuestCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}

