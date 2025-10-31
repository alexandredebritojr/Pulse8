using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Guests.Commands.UpdateGuest;

public record UpdateGuestCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public Guid EventId { get; init; }
}

