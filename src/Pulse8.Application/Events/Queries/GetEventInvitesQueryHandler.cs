using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Pulse8.Application.Events.Queries;

public class GetEventInvitesQueryHandler : IRequestHandler<GetEventInvitesQuery, Result<GetEventInvitesResponse>>
{
    private readonly IEventInviteRepository _eventInviteRepository;
    private readonly ILogger<GetEventInvitesQueryHandler> _logger;

    public GetEventInvitesQueryHandler(
        IEventInviteRepository eventInviteRepository,
        ILogger<GetEventInvitesQueryHandler> logger)
    {
        _eventInviteRepository = eventInviteRepository;
        _logger = logger;
    }

    public async Task<Result<GetEventInvitesResponse>> Handle(GetEventInvitesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Buscando convites do evento {EventId}", request.EventId);

            var invites = await _eventInviteRepository.GetByEventIdAsync(request.EventId, cancellationToken);

            var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:3000";

            var inviteDtos = invites.Select(invite => new EventInviteDto
            {
                Id = invite.Id,
                Token = invite.Token,
                Email = invite.Email,
                InviteMessage = invite.InviteMessage,
                Status = invite.Status,
                ExpiresAt = invite.ExpiresAt,
                AcceptedAt = invite.AcceptedAt,
                CreatedAt = invite.CreatedAt,
                CreatedByUserName = $"{invite.CreatedBy?.FirstName} {invite.CreatedBy?.LastName}".Trim(),
                AcceptedByUserName = invite.AcceptedBy != null 
                    ? $"{invite.AcceptedBy.FirstName} {invite.AcceptedBy.LastName}".Trim() 
                    : null,
                InviteUrl = $"{frontendUrl}/invite/{invite.Token}"
            }).ToList();

            var response = new GetEventInvitesResponse
            {
                Invites = inviteDtos
            };

            _logger.LogInformation("Encontrados {Count} convites para o evento {EventId}", inviteDtos.Count, request.EventId);
            return Result<GetEventInvitesResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar convites do evento {EventId}", request.EventId);
            return Result<GetEventInvitesResponse>.Failure("Erro interno do servidor");
        }
    }
}



