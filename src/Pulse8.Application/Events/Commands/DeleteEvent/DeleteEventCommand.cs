using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Events.Commands.DeleteEvent;

public record DeleteEventCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}

