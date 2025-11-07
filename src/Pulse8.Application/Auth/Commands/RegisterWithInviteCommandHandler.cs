using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Auth.Models;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Pulse8.Application.Auth.Commands;

public class RegisterWithInviteCommandHandler : IRequestHandler<RegisterWithInviteCommand, Result<RegisterResponse>>
{
    private readonly IEventInviteRepository _eventInviteRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<RegisterWithInviteCommandHandler> _logger;

    public RegisterWithInviteCommandHandler(
        IEventInviteRepository eventInviteRepository,
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IApplicationDbContext context,
        ILogger<RegisterWithInviteCommandHandler> logger)
    {
        _eventInviteRepository = eventInviteRepository;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<RegisterResponse>> Handle(RegisterWithInviteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Registro com convite iniciado para email: {Email}", request.Email);

            // Validar token
            var invite = await _eventInviteRepository.GetByTokenAsync(request.Token, cancellationToken);
            if (invite == null)
            {
                _logger.LogWarning("Token de convite inválido: {Token}", request.Token);
                return Result<RegisterResponse>.Failure("Convite inválido ou não encontrado");
            }

            // Verificar se expirou
            if (DateTime.UtcNow > invite.ExpiresAt)
            {
                invite.Status = InviteStatus.Expired;
                await _eventInviteRepository.UpdateAsync(invite, cancellationToken);
                _logger.LogWarning("Convite expirado: {Token}", request.Token);
                return Result<RegisterResponse>.Failure("Este convite expirou");
            }

            // Verificar status
            if (invite.Status != InviteStatus.Pending)
            {
                _logger.LogWarning("Convite não está pendente: {Token}, Status: {Status}", request.Token, invite.Status);
                return Result<RegisterResponse>.Failure("Este convite não está mais disponível");
            }

            // Verificar se email foi especificado no convite e se bate
            if (!string.IsNullOrWhiteSpace(invite.Email) && invite.Email != request.Email)
            {
                _logger.LogWarning("Email do convite não confere: {InviteEmail} != {RequestEmail}", 
                    invite.Email, request.Email);
                return Result<RegisterResponse>.Failure("O email fornecido não corresponde ao email do convite");
            }

            // Verificar se email já existe
            var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (existingUser != null)
            {
                _logger.LogWarning("Email já cadastrado: {Email}", request.Email);
                return Result<RegisterResponse>.Failure("Este email já está cadastrado. Faça login para aceitar o convite.");
            }

            // Buscar evento e organização
            var eventEntity = await _context.Events
                .Include(e => e.Organization)
                .FirstOrDefaultAsync(e => e.Id == invite.EventId, cancellationToken);

            if (eventEntity == null)
            {
                _logger.LogError("Evento não encontrado: {EventId}", invite.EventId);
                return Result<RegisterResponse>.Failure("Evento associado ao convite não foi encontrado");
            }

            // Criar usuário
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Phone = request.Phone ?? string.Empty,
                Document = request.Document ?? string.Empty,
                ProfilePicture = request.ProfilePicture,
                Status = UserStatus.Active
            };

            await _userRepository.AddAsync(user, cancellationToken);
            _logger.LogInformation("Usuário criado: {UserId}", user.Id);

            // Criar UserOrganization (tipo Promoter) com status Ativo
            var userOrganization = new UserOrganization
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                OrganizationId = eventEntity.OrganizationId,
                Type = UserOrganizationType.Promoter,
                Status = UserOrganizationStatus.Active
            };

            await _context.UserOrganizations.AddAsync(userOrganization, cancellationToken);
            _logger.LogInformation("UserOrganization criada: {UserOrganizationId}, Tipo: Promoter, Status: Active", userOrganization.Id);

            // Criar Promoter vinculado ao evento
            var promoter = new Promoter
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                EventId = invite.EventId,
                Status = PromoterStatus.Pending,
                CommissionRate = 0,
                TotalSales = 0,
                TotalCommission = 0
            };

            await _context.Promoters.AddAsync(promoter, cancellationToken);
            _logger.LogInformation("Promoter criado: {PromoterId}, EventId: {EventId}", promoter.Id, invite.EventId);

            // Marcar convite como aceito
            invite.Status = InviteStatus.Accepted;
            invite.AcceptedAt = DateTime.UtcNow;
            invite.AcceptedByUserId = user.Id;
            await _eventInviteRepository.UpdateAsync(invite, cancellationToken);

            // Salvar todas as mudanças
            await _context.SaveChangesAsync(cancellationToken);

            // Mapear para UserResponse
            var userResponse = new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Status = user.Status.ToString().ToLower(),
                OrganizationId = eventEntity.OrganizationId,
                ProfilePicture = user.ProfilePicture,
                UserOrganizationType = (int)UserOrganizationType.Promoter,
                UserOrganizationTypeName = UserOrganizationType.Promoter.ToString()
            };

            // Gerar token JWT
            var token = _jwtTokenGenerator.GenerateToken(userResponse);
            var expiresAt = DateTime.UtcNow.AddMinutes(60);

            _logger.LogInformation("Registro com convite concluído com sucesso: {Email}, UserId: {UserId}", 
                request.Email, user.Id);

            var response = new RegisterResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = userResponse
            };

            return Result<RegisterResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao registrar com convite para email: {Email}", request.Email);
            return Result<RegisterResponse>.Failure("Erro interno do servidor");
        }
    }
}



