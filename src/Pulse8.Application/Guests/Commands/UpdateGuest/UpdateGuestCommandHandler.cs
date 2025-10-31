using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Guests.Commands.UpdateGuest;

public class UpdateGuestCommandHandler : IRequestHandler<UpdateGuestCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateGuestCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateGuestCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"🔍 UpdateGuestCommandHandler: Iniciando atualização do guest {request.Id}");
        Console.WriteLine($"🔍 UpdateGuestCommandHandler: FirstName = '{request.FirstName}'");
        Console.WriteLine($"🔍 UpdateGuestCommandHandler: LastName = '{request.LastName}'");
        Console.WriteLine($"🔍 UpdateGuestCommandHandler: Email = '{request.Email}'");
        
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

        // Verificar se já existe outro convidado com o mesmo documento para este evento
        var existingGuest = await _context.Guests
            .FirstOrDefaultAsync(eg => eg.EventId == guest.EventId && 
                                    eg.Document == request.Document && 
                                    eg.Id != request.Id, cancellationToken);

        if (existingGuest != null)
        {
            return Result<Guid>.Failure("Já existe um convidado com este documento para este evento.");
        }

        Console.WriteLine($"🔍 UpdateGuestCommandHandler: Antes da atualização - Name = '{guest.Name}'");
        
        guest.Name = request.Name;
        guest.Email = request.Email;
        guest.Phone = request.Phone;
        guest.Document = request.Document;
        guest.EventId = request.EventId;

        Console.WriteLine($"🔍 UpdateGuestCommandHandler: Após atribuição - Name = '{guest.Name}'");

        await _context.SaveChangesAsync(cancellationToken);
        
        Console.WriteLine($"✅ UpdateGuestCommandHandler: Guest {guest.Id} atualizado com sucesso");

        return Result<Guid>.Success(guest.Id);
    }

}

