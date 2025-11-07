using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Pulse8.Application.Events.Commands;

public class CreateEventInviteCommandHandler : IRequestHandler<CreateEventInviteCommand, Result<CreateEventInviteResponse>>
{
    private readonly IEventInviteRepository _eventInviteRepository;
    private readonly IRepository<Event> _eventRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CreateEventInviteCommandHandler> _logger;
    private readonly IEmailService _emailService;

    public CreateEventInviteCommandHandler(
        IEventInviteRepository eventInviteRepository,
        IRepository<Event> eventRepository,
        ICurrentUserService currentUserService,
        IApplicationDbContext context,
        ILogger<CreateEventInviteCommandHandler> logger,
        IEmailService emailService)
    {
        _eventInviteRepository = eventInviteRepository;
        _eventRepository = eventRepository;
        _currentUserService = currentUserService;
        _context = context;
        _logger = logger;
        _emailService = emailService;
    }

    public async Task<Result<CreateEventInviteResponse>> Handle(CreateEventInviteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Criando convite para evento {EventId}", request.EventId);

            // Buscar evento
            var eventEntity = await _eventRepository.GetByIdAsync(request.EventId, cancellationToken);
            if (eventEntity == null)
            {
                _logger.LogWarning("Evento não encontrado: {EventId}", request.EventId);
                return Result<CreateEventInviteResponse>.Failure("Evento não encontrado");
            }

            // Verificar se o usuário atual é admin da organização do evento
            var currentUserIdString = _currentUserService.UserId;
            if (string.IsNullOrEmpty(currentUserIdString) || !Guid.TryParse(currentUserIdString, out var currentUserId))
            {
                return Result<CreateEventInviteResponse>.Failure("Usuário não autenticado");
            }

            var userOrganization = await _context.UserOrganizations
                .FirstOrDefaultAsync(uo => uo.UserId == currentUserId && 
                                          uo.OrganizationId == eventEntity.OrganizationId &&
                                          uo.Type == UserOrganizationType.Admin &&
                                          uo.Status == UserOrganizationStatus.Active, cancellationToken);

            if (userOrganization == null)
            {
                _logger.LogWarning("Usuário {UserId} não tem permissão para criar convites no evento {EventId}", 
                    currentUserId, request.EventId);
                return Result<CreateEventInviteResponse>.Failure("Você não tem permissão para criar convites para este evento");
            }

            // Gerar token único
            var token = Guid.NewGuid().ToString("N") + "-" + DateTime.UtcNow.Ticks.ToString("X");

            // Calcular data de expiração
            var expiresAt = DateTime.UtcNow.AddDays(request.ExpiresInDays);

            // Criar convite
            var invite = new EventInvite
            {
                Id = Guid.NewGuid(),
                EventId = request.EventId,
                OrganizationId = eventEntity.OrganizationId,
                CreatedByUserId = currentUserId,
                Token = token,
                Email = request.Email ?? string.Empty,
                InviteMessage = request.InviteMessage,
                Status = InviteStatus.Pending,
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow
            };

            await _eventInviteRepository.AddAsync(invite, cancellationToken);

            // Construir URL do convite (será configurável via variável de ambiente)
            var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:3000";
            var inviteUrl = $"{frontendUrl}/invite/{token}";

            _logger.LogInformation("Convite criado com sucesso: {InviteId}, Token: {Token}", invite.Id, token);

            // Enviar email se um email foi fornecido
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                try
                {
                    var organization = await _context.Organizations
                        .FirstOrDefaultAsync(o => o.Id == eventEntity.OrganizationId, cancellationToken);
                    
                    var organizationName = organization?.Name ?? "Organização";
                    var eventName = eventEntity.Name;
                    
                    var emailSubject = $"Convite para ser Promoter do evento: {eventName}";
                    var emailBody = $@"
Olá!

Você foi convidado(a) para ser Promoter do evento ""{eventName}"" da organização ""{organizationName}"".

{(string.IsNullOrWhiteSpace(request.InviteMessage) ? "" : $"Mensagem do organizador:\n{request.InviteMessage}\n\n")}
Para aceitar o convite, clique no link abaixo:

{inviteUrl}

Este convite expira em {request.ExpiresInDays} dia(s) ({expiresAt:dd/MM/yyyy HH:mm} UTC).

Se você não solicitou este convite, pode ignorar este email.

Atenciosamente,
Equipe Pulse8
";

                    await _emailService.SendEmailAsync(request.Email, emailSubject, emailBody);
                    _logger.LogInformation("Email de convite enviado com sucesso para {Email}", request.Email);
                }
                catch (Exception emailEx)
                {
                    // Log do erro mas não falha a criação do convite
                    _logger.LogError(emailEx, "Erro ao enviar email de convite para {Email}, mas o convite foi criado", request.Email);
                }
            }

            var response = new CreateEventInviteResponse
            {
                InviteId = invite.Id,
                Token = token,
                InviteUrl = inviteUrl,
                ExpiresAt = expiresAt
            };

            return Result<CreateEventInviteResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar convite para evento {EventId}", request.EventId);
            return Result<CreateEventInviteResponse>.Failure("Erro interno do servidor");
        }
    }
}

