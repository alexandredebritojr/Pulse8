using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Guests.Queries.GetAllGuests;

namespace Pulse8.Application.Guests.Queries.GetGuestById;

public class GetGuestByIdQueryHandler : IRequestHandler<GetGuestByIdQuery, Result<GetGuests.GuestDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetGuestByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<GetGuests.GuestDto>> Handle(GetGuestByIdQuery request, CancellationToken cancellationToken)
    {
        var guest = await _context.Guests
            .Include(eg => eg.Event)
            .FirstOrDefaultAsync(eg => eg.Id == request.Id && 
                                    eg.Event.OrganizationId == _currentUserService.OrganizationId, 
                                cancellationToken);

        if (guest == null)
        {
            return Result<GetGuests.GuestDto>.Failure("Guest not found.");
        }

        var guestDto = new GetGuests.GuestDto
        {
            Id = guest.Id,
            Name = guest.Name,
            Email = guest.Email,
            Phone = guest.Phone,
            Document = guest.Document,
            CheckInDate = guest.CheckInDate,
            EventId = guest.EventId,
            EventName = guest.Event?.Name ?? string.Empty
        };

        return Result<GetGuests.GuestDto>.Success(guestDto);
    }
}
