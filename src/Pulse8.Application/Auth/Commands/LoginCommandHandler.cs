using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Auth.Models;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Pulse8.Application.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<LoginCommandHandler> _logger;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<LoginCommandHandler> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _logger = logger;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Tentativa de login para {Email}", request.Email);

            // Buscar usuário no banco de dados
            var user = await _userRepository.GetByEmailAsync(request.Email);
            
            if (user == null)
            {
                _logger.LogWarning("Usuário não encontrado: {Email}", request.Email);
                return Result<LoginResponse>.Failure("Credenciais inválidas");
            }
            
            _logger.LogInformation("Usuário encontrado: {UserId}, UserOrganizations count: {Count}", 
                user.Id, user.UserOrganizations?.Count() ?? 0);
            
            // Log de todas as UserOrganizations para debug
            if (user.UserOrganizations != null && user.UserOrganizations.Any())
            {
                foreach (var uo in user.UserOrganizations)
                {
                    _logger.LogInformation("UserOrganization - Id: {Id}, UserId: {UserId}, OrganizationId: {OrgId}, Type: {Type}, Status: {Status}", 
                        uo.Id, uo.UserId, uo.OrganizationId, uo.Type, uo.Status);
                }
            }
            else
            {
                _logger.LogWarning("Usuário {UserId} não possui UserOrganizations", user.Id);
            }

            // Verificar se o usuário está ativo
            if (user.Status != UserStatus.Active)
            {
                _logger.LogWarning("Usuário inativo: {Email}", request.Email);
                return Result<LoginResponse>.Failure("Usuário inativo");
            }

            // Verificar senha
            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Senha incorreta para {Email}", request.Email);
                return Result<LoginResponse>.Failure("Credenciais inválidas");
            }

            // Atualizar último login
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user, cancellationToken);

            // Mapear para UserResponse
            // Buscar a primeira organização ativa do usuário
            var userOrganization = user.UserOrganizations?.FirstOrDefault(uo => uo.Status == UserOrganizationStatus.Active);
            
            // Se não encontrou uma ativa, buscar qualquer uma (pode ser que o status esteja diferente)
            if (userOrganization == null && user.UserOrganizations != null && user.UserOrganizations.Any())
            {
                _logger.LogWarning("No active UserOrganization found, trying to get first available for user {Email}", request.Email);
                userOrganization = user.UserOrganizations.FirstOrDefault();
                if (userOrganization != null)
                {
                    _logger.LogInformation("Using first available UserOrganization - Type: {Type}, Status: {Status}, OrganizationId: {OrgId}", 
                        userOrganization.Type, userOrganization.Status, userOrganization.OrganizationId);
                }
            }
            
            _logger.LogInformation("UserOrganizations count: {Count}", user.UserOrganizations?.Count() ?? 0);
            if (userOrganization != null)
            {
                _logger.LogInformation("UserOrganization found - Type: {Type}, OrganizationId: {OrgId}, Status: {Status}", 
                    userOrganization.Type, userOrganization.OrganizationId, userOrganization.Status);
            }
            else
            {
                _logger.LogWarning("No UserOrganization found for user {Email} (UserId: {UserId})", request.Email, user.Id);
            }
            
            var userResponse = new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Status = user.Status.ToString().ToLower(),
                OrganizationId = userOrganization?.OrganizationId,
                LastLogin = user.LastLoginAt,
                UserOrganizationType = userOrganization != null ? (int)userOrganization.Type : null,
                UserOrganizationTypeName = userOrganization?.Type.ToString(),
                ProfilePicture = user.ProfilePicture
            };
            
            _logger.LogInformation("UserResponse created - OrganizationId: {OrgId}, UserOrganizationType: {Type}, UserOrganizationTypeName: {TypeName}", 
                userResponse.OrganizationId, userResponse.UserOrganizationType, userResponse.UserOrganizationTypeName);

            // Criar lista de organizações do usuário
            var userOrganizationsList = new List<UserOrganizationInfo>();
            if (user.UserOrganizations != null && user.UserOrganizations.Any())
            {
                foreach (var uo in user.UserOrganizations)
                {
                    // Garantir que a organização foi carregada
                    if (uo.Organization != null)
                    {
                        userOrganizationsList.Add(new UserOrganizationInfo
                        {
                            OrganizationId = uo.OrganizationId,
                            OrganizationName = uo.Organization.Name,
                            UserOrganizationType = (int)uo.Type,
                            UserOrganizationTypeName = uo.Type.ToString(),
                            Status = uo.Status.ToString()
                        });
                    }
                }
                
                _logger.LogInformation("Total de organizações encontradas: {Count}", userOrganizationsList.Count);
            }

            // Gerar token JWT
            var token = _jwtTokenGenerator.GenerateToken(userResponse);
            var expiresAt = DateTime.UtcNow.AddMinutes(60);

            _logger.LogInformation("Login bem-sucedido para {Email}", request.Email);

            var response = new LoginResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = userResponse,
                UserOrganizations = userOrganizationsList
            };

            return Result<LoginResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao fazer login para {Email}", request.Email);
            return Result<LoginResponse>.Failure("Erro interno do servidor");
        }
    }
}
