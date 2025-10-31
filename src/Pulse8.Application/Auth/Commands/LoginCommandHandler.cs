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
            
            var userResponse = new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Status = user.Status.ToString().ToLower(),
                OrganizationId = userOrganization?.OrganizationId,
                LastLogin = user.LastLoginAt
            };

            // Gerar token JWT
            var token = _jwtTokenGenerator.GenerateToken(userResponse);
            var expiresAt = DateTime.UtcNow.AddMinutes(60);

            _logger.LogInformation("Login bem-sucedido para {Email}", request.Email);

            var response = new LoginResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = userResponse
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
