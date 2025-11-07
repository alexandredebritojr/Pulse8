using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Pulse8.Application.Events.Queries;

public class ValidateInviteTokenQueryHandler : IRequestHandler<ValidateInviteTokenQuery, Result<ValidateInviteTokenResponse>>
{
    private readonly IEventInviteRepository _eventInviteRepository;
    private readonly ILogger<ValidateInviteTokenQueryHandler> _logger;

    public ValidateInviteTokenQueryHandler(
        IEventInviteRepository eventInviteRepository,
        ILogger<ValidateInviteTokenQueryHandler> logger)
    {
        _eventInviteRepository = eventInviteRepository;
        _logger = logger;
    }

    public async Task<Result<ValidateInviteTokenResponse>> Handle(ValidateInviteTokenQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Validando token de convite: {Token}", request.Token);

            // Buscar convite por token
            var invite = await _eventInviteRepository.GetByTokenAsync(request.Token, cancellationToken);
            if (invite == null)
            {
                _logger.LogWarning("Token de convite não encontrado: {Token}", request.Token);
                return Result<ValidateInviteTokenResponse>.Failure("Convite inválido ou não encontrado");
            }

            // Verificar se expirou
            var isExpired = DateTime.UtcNow > invite.ExpiresAt;
            if (isExpired && invite.Status == InviteStatus.Pending)
            {
                // Marcar como expirado
                invite.Status = InviteStatus.Expired;
                await _eventInviteRepository.UpdateAsync(invite, cancellationToken);
                _logger.LogWarning("Convite expirado: {Token}", request.Token);
                return Result<ValidateInviteTokenResponse>.Failure("Este convite expirou");
            }

            // Verificar status
            if (invite.Status == InviteStatus.Cancelled)
            {
                _logger.LogWarning("Convite cancelado: {Token}", request.Token);
                return Result<ValidateInviteTokenResponse>.Failure("Este convite foi cancelado");
            }

            // Se o convite tem email específico e já foi aceito, não pode ser usado novamente
            // Se o convite não tem email, pode ser usado múltiplas vezes mesmo se já foi aceito
            if (!string.IsNullOrWhiteSpace(invite.Email) && invite.Status == InviteStatus.Accepted)
            {
                _logger.LogWarning("Convite com email já aceito: {Token}", request.Token);
                return Result<ValidateInviteTokenResponse>.Failure("Este convite já foi aceito");
            }

            var invitedEmail = string.IsNullOrWhiteSpace(invite.Email) ? null : invite.Email;
            
            var response = new ValidateInviteTokenResponse
            {
                InviteId = invite.Id,
                EventId = invite.EventId,
                EventName = invite.Event?.Name ?? string.Empty,
                EventDescription = invite.Event?.Description ?? string.Empty,
                OrganizationId = invite.OrganizationId,
                OrganizationName = invite.Organization?.Name ?? string.Empty,
                InviteMessage = invite.InviteMessage,
                InvitedEmail = invitedEmail,
                ExpiresAt = invite.ExpiresAt,
                IsExpired = isExpired,
                IsAccepted = invite.Status == InviteStatus.Accepted,
                IsCancelled = invite.Status == InviteStatus.Cancelled
            };

            _logger.LogInformation("Token validado com sucesso: {Token}, EventId: {EventId}, InvitedEmail: {InvitedEmail}", 
                request.Token, invite.EventId, invitedEmail ?? "null");
            return Result<ValidateInviteTokenResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar token de convite: {Token}", request.Token);
            return Result<ValidateInviteTokenResponse>.Failure("Erro interno do servidor");
        }
    }
}

