using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Pulse8.Application.Events.Commands;

public class AcceptEventInviteCommandHandler : IRequestHandler<AcceptEventInviteCommand, Result<AcceptEventInviteResponse>>
{
    private readonly IEventInviteRepository _eventInviteRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<AcceptEventInviteCommandHandler> _logger;

    public AcceptEventInviteCommandHandler(
        IEventInviteRepository eventInviteRepository,
        ICurrentUserService currentUserService,
        IApplicationDbContext context,
        ILogger<AcceptEventInviteCommandHandler> logger)
    {
        _eventInviteRepository = eventInviteRepository;
        _currentUserService = currentUserService;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<AcceptEventInviteResponse>> Handle(AcceptEventInviteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var currentUserIdString = _currentUserService.UserId;
            if (string.IsNullOrEmpty(currentUserIdString) || !Guid.TryParse(currentUserIdString, out var currentUserId))
            {
                return Result<AcceptEventInviteResponse>.Failure("Usuário não autenticado");
            }

            _logger.LogInformation("Aceitando convite: {Token}, UserId: {UserId}", request.Token, currentUserId);

            // Validar token
            var invite = await _eventInviteRepository.GetByTokenAsync(request.Token, cancellationToken);
            if (invite == null)
            {
                _logger.LogWarning("Token de convite inválido: {Token}", request.Token);
                return Result<AcceptEventInviteResponse>.Failure("Convite inválido ou não encontrado");
            }

            // Verificar se expirou
            if (DateTime.UtcNow > invite.ExpiresAt)
            {
                invite.Status = InviteStatus.Expired;
                await _eventInviteRepository.UpdateAsync(invite, cancellationToken);
                _logger.LogWarning("Convite expirado: {Token}", request.Token);
                return Result<AcceptEventInviteResponse>.Failure("Este convite expirou");
            }

            // Verificar status
            // Se o convite tem email específico, só pode ser aceito uma vez (deve estar Pending)
            // Se o convite não tem email, pode ser aceito múltiplas vezes (pode estar Pending ou Accepted)
            if (string.IsNullOrWhiteSpace(invite.Email))
            {
                // Convite sem email: pode ser usado múltiplas vezes
                // Verificar apenas se não está cancelado ou expirado
                if (invite.Status == InviteStatus.Cancelled)
                {
                    _logger.LogWarning("Convite cancelado: {Token}, Status: {Status}", request.Token, invite.Status);
                    return Result<AcceptEventInviteResponse>.Failure("Este convite foi cancelado");
                }
                // Permitir aceitar mesmo se já foi aceito antes (múltiplos promoters podem usar o mesmo link)
            }
            else
            {
                // Convite com email: só pode ser aceito uma vez
                if (invite.Status != InviteStatus.Pending)
                {
                    _logger.LogWarning("Convite não está pendente: {Token}, Status: {Status}", request.Token, invite.Status);
                    return Result<AcceptEventInviteResponse>.Failure("Este convite não está mais disponível");
                }
            }

            // Verificar se email do convite bate com o usuário logado (se especificado)
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId, cancellationToken);
            if (user == null)
            {
                return Result<AcceptEventInviteResponse>.Failure("Usuário não encontrado");
            }

            if (!string.IsNullOrWhiteSpace(invite.Email) && invite.Email != user.Email)
            {
                _logger.LogWarning("Email do convite não confere: {InviteEmail} != {UserEmail}", 
                    invite.Email, user.Email);
                return Result<AcceptEventInviteResponse>.Failure("Este convite foi enviado para outro email");
            }

            // Verificar se já é Promoter deste evento
            var existingPromoter = await _context.Promoters
                .FirstOrDefaultAsync(p => p.UserId == currentUserId && p.EventId == invite.EventId, cancellationToken);

            if (existingPromoter != null)
            {
                _logger.LogWarning("Usuário {UserId} já é Promoter do evento {EventId}", 
                    currentUserId, invite.EventId);
                return Result<AcceptEventInviteResponse>.Failure("Você já é Promoter deste evento");
            }

            // Buscar evento
            var eventEntity = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == invite.EventId, cancellationToken);

            if (eventEntity == null)
            {
                _logger.LogError("Evento não encontrado: {EventId}", invite.EventId);
                return Result<AcceptEventInviteResponse>.Failure("Evento associado ao convite não foi encontrado");
            }

            // Verificar se já existe UserOrganization para esta organização
            var userOrganization = await _context.UserOrganizations
                .FirstOrDefaultAsync(uo => uo.UserId == currentUserId && 
                                          uo.OrganizationId == invite.OrganizationId, cancellationToken);

            if (userOrganization == null)
            {
                // Criar UserOrganization (tipo Promoter) com status Ativo
                userOrganization = new UserOrganization
                {
                    Id = Guid.NewGuid(),
                    UserId = currentUserId,
                    OrganizationId = invite.OrganizationId,
                    Type = UserOrganizationType.Promoter,
                    Status = UserOrganizationStatus.Active
                };

                await _context.UserOrganizations.AddAsync(userOrganization, cancellationToken);
                _logger.LogInformation("UserOrganization criada: {UserOrganizationId}, UserId: {UserId}, OrganizationId: {OrgId}, Tipo: Promoter, Status: Active", 
                    userOrganization.Id, currentUserId, invite.OrganizationId);
            }
            else
            {
                // Se já existe, verificar se precisa atualizar
                _logger.LogInformation("UserOrganization já existe: {UserOrganizationId}, Tipo atual: {Type}, Status: {Status}", 
                    userOrganization.Id, userOrganization.Type, userOrganization.Status);
                
                // Se o status atual é Pending, atualizar para Active
                if (userOrganization.Status == UserOrganizationStatus.Pending)
                {
                    userOrganization.Status = UserOrganizationStatus.Active;
                    _logger.LogInformation("UserOrganization atualizada para Active: {UserOrganizationId}", userOrganization.Id);
                }
            }

            // Criar Promoter vinculado ao evento
            var promoter = new Promoter
            {
                Id = Guid.NewGuid(),
                UserId = currentUserId,
                EventId = invite.EventId,
                Status = PromoterStatus.Pending,
                CommissionRate = 0,
                TotalSales = 0,
                TotalCommission = 0
            };

            await _context.Promoters.AddAsync(promoter, cancellationToken);
            _logger.LogInformation("Promoter criado: {PromoterId}, EventId: {EventId}", promoter.Id, invite.EventId);

            // Marcar convite como aceito apenas se tiver email específico
            // Convites sem email podem ser usados múltiplas vezes, então não marcamos como Accepted
            if (!string.IsNullOrWhiteSpace(invite.Email))
            {
                // Convite com email: marcar como aceito (só pode ser usado uma vez)
                invite.Status = InviteStatus.Accepted;
                invite.AcceptedAt = DateTime.UtcNow;
                invite.AcceptedByUserId = currentUserId;
                invite.UpdatedAt = DateTime.UtcNow;
                
                _logger.LogInformation("Convite com email marcado como aceito: {InviteId}, Status: Accepted, AcceptedBy: {UserId}", 
                    invite.Id, currentUserId);
            }
            else
            {
                // Convite sem email: apenas atualizar UpdatedAt (pode ser usado múltiplas vezes)
                invite.UpdatedAt = DateTime.UtcNow;
                
                _logger.LogInformation("Convite sem email atualizado (pode ser reutilizado): {InviteId}, AcceptedBy: {UserId}", 
                    invite.Id, currentUserId);
            }
            
            // Garantir que todos os DateTime sejam UTC (especialmente os que foram lidos do banco)
            // Isso evita problemas com PostgreSQL que requer UTC para timestamp with time zone
            if (invite.CreatedAt.Kind != DateTimeKind.Utc)
            {
                invite.CreatedAt = DateTime.SpecifyKind(invite.CreatedAt, DateTimeKind.Utc);
            }
            if (invite.ExpiresAt.Kind != DateTimeKind.Utc)
            {
                invite.ExpiresAt = DateTime.SpecifyKind(invite.ExpiresAt, DateTimeKind.Utc);
            }

            // Log antes de salvar
            _logger.LogInformation("Preparando para salvar mudanças. UserOrganization: {UserOrgId}, Promoter: {PromoterId}, Invite: {InviteId}", 
                userOrganization?.Id, promoter.Id, invite.Id);

            // Salvar todas as mudanças de uma vez
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Mudanças salvas com sucesso no banco de dados");
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Erro ao salvar no banco de dados. Entries: {Entries}", 
                    string.Join(", ", dbEx.Entries.Select(e => $"{e.Entity.GetType().Name} - {e.State}")));
                
                // Log detalhado da exceção interna do banco
                if (dbEx.InnerException != null)
                {
                    _logger.LogError(dbEx.InnerException, "Exceção interna do banco de dados: {Message}", 
                        dbEx.InnerException.Message);
                }
                
                throw;
            }

            _logger.LogInformation("Convite aceito com sucesso: {Token}, UserId: {UserId}, EventId: {EventId}", 
                request.Token, currentUserId, invite.EventId);

            var response = new AcceptEventInviteResponse
            {
                Message = "Convite aceito com sucesso! Você agora é um Promoter deste evento.",
                EventId = invite.EventId,
                EventName = eventEntity.Name
            };

            return Result<AcceptEventInviteResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao aceitar convite: {Token}. Exceção: {ExceptionType}, Mensagem: {Message}, StackTrace: {StackTrace}", 
                request.Token, ex.GetType().Name, ex.Message, ex.StackTrace);
            
            // Log da exceção interna se houver
            if (ex.InnerException != null)
            {
                _logger.LogError(ex.InnerException, "Exceção interna ao aceitar convite: {InnerExceptionType}, Mensagem: {InnerMessage}", 
                    ex.InnerException.GetType().Name, ex.InnerException.Message);
            }
            
            return Result<AcceptEventInviteResponse>.Failure($"Erro interno do servidor: {ex.Message}");
        }
    }
}

