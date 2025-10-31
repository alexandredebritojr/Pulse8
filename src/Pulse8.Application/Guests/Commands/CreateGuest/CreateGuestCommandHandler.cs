using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Guests.Commands.CreateGuest;

public class CreateGuestCommandHandler : IRequestHandler<CreateGuestCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateGuestCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateGuestCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        // Verificar se o evento existe
        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.EventId && 
                                    e.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (@event == null)
        {
            return Result<Guid>.Failure("Event not found.");
        }

        // Verificar se já existe um convidado com o mesmo documento para este evento
        var existingGuest = await _context.Guests
            .FirstOrDefaultAsync(eg => eg.EventId == request.EventId && 
                                     eg.Document == request.Document, cancellationToken);

        if (existingGuest != null)
        {
            return Result<Guid>.Failure("Já existe um convidado com este documento para este evento.");
        }

        var guest = new Guest
        {
            Name = request.FirstName + " " + request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            Document = request.Document,
            EventId = request.EventId
        };

        _context.Guests.Add(guest);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(guest.Id);
    }

}

