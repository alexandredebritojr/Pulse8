using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Guests.Commands.DeleteGuest;

public class DeleteGuestCommandHandler : IRequestHandler<DeleteGuestCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteGuestCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeleteGuestCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var guest = await _context.Guests
            .FirstOrDefaultAsync(eg => eg.Id == request.Id, cancellationToken);

        if (guest == null)
        {
            return Result<Guid>.Failure("Guest not found.");
        }

        // Hard delete - remove the guest from the database
        _context.Guests.Remove(guest);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(guest.Id);
    }
}

