using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Events.Commands.DeleteEvent;

public class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteEventCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.Id && 
                                    e.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (@event == null)
        {
            return Result<Guid>.Failure("Event not found.");
        }

        // Verificar se o evento já foi iniciado
        if (@event.Status == Domain.Entities.EventStatus.Active || @event.Status == Domain.Entities.EventStatus.Completed)
        {
            return Result<Guid>.Failure("Não é possível excluir um evento que já foi iniciado ou concluído.");
        }

        // Hard delete - Remove o evento fisicamente do banco
        _context.Events.Remove(@event);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(@event.Id);
    }
}

