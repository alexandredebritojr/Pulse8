using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Guests.Queries.GetGuests;
using Pulse8.Application.Guests.Queries.GetAllGuests;

namespace Pulse8.Application.Guests.Queries.GetGuestById;

public record GetGuestByIdQuery : IRequest<Result<GetGuests.GuestDto>>
{
    public Guid Id { get; init; }
}
