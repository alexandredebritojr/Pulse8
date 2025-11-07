using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Pulse8.Application.Events.Commands;

public class CancelEventInviteCommandHandler : IRequestHandler<CancelEventInviteCommand, Result<CancelEventInviteResponse>>
{
    private readonly IEventInviteRepository _eventInviteRepository;
    private readonly IRepository<Event> _eventRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CancelEventInviteCommandHandler> _logger;

    public CancelEventInviteCommandHandler(
        IEventInviteRepository eventInviteRepository,
        IRepository<Event> eventRepository,
        ICurrentUserService currentUserService,
        IApplicationDbContext context,
        ILogger<CancelEventInviteCommandHandler> logger)
    {
        _eventInviteRepository = eventInviteRepository;
        _eventRepository = eventRepository;
        _currentUserService = currentUserService;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<CancelEventInviteResponse>> Handle(CancelEventInviteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Cancelando convite {InviteId}", request.InviteId);

            var currentUserIdString = _currentUserService.UserId;
            if (string.IsNullOrEmpty(currentUserIdString) || !Guid.TryParse(currentUserIdString, out var currentUserId))
            {
                return Result<CancelEventInviteResponse>.Failure("Usuário não autenticado");
            }

            // Buscar convite
            var invite = await _eventInviteRepository.GetByIdAsync(request.InviteId, cancellationToken);
            if (invite == null)
            {
                _logger.LogWarning("Convite não encontrado: {InviteId}", request.InviteId);
                return Result<CancelEventInviteResponse>.Failure("Convite não encontrado");
            }

            // Buscar evento
            var eventEntity = await _eventRepository.GetByIdAsync(invite.EventId, cancellationToken);
            if (eventEntity == null)
            {
                _logger.LogError("Evento não encontrado: {EventId}", invite.EventId);
                return Result<CancelEventInviteResponse>.Failure("Evento não encontrado");
            }

            // Verificar permissões (apenas admin da organização pode cancelar)
            var userOrganization = await _context.UserOrganizations
                .FirstOrDefaultAsync(uo => uo.UserId == currentUserId && 
                                          uo.OrganizationId == eventEntity.OrganizationId &&
                                          uo.Type == UserOrganizationType.Admin &&
                                          uo.Status == UserOrganizationStatus.Active, cancellationToken);

            if (userOrganization == null)
            {
                _logger.LogWarning("Usuário {UserId} não tem permissão para cancelar convite {InviteId}", 
                    currentUserId, request.InviteId);
                return Result<CancelEventInviteResponse>.Failure("Você não tem permissão para cancelar este convite");
            }

            // Verificar se já foi aceito
            if (invite.Status == InviteStatus.Accepted)
            {
                _logger.LogWarning("Tentativa de cancelar convite já aceito: {InviteId}", request.InviteId);
                return Result<CancelEventInviteResponse>.Failure("Não é possível cancelar um convite que já foi aceito");
            }

            // Marcar como cancelado
            invite.Status = InviteStatus.Cancelled;
            invite.UpdatedAt = DateTime.UtcNow;
            await _eventInviteRepository.UpdateAsync(invite, cancellationToken);

            _logger.LogInformation("Convite cancelado com sucesso: {InviteId}", request.InviteId);

            var response = new CancelEventInviteResponse
            {
                Message = "Convite cancelado com sucesso"
            };

            return Result<CancelEventInviteResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao cancelar convite {InviteId}", request.InviteId);
            return Result<CancelEventInviteResponse>.Failure("Erro interno do servidor");
        }
    }
}

