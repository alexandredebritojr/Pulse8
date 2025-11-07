using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Pulse8.Application.Auth.Commands;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result<ChangePasswordResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<ChangePasswordCommandHandler> _logger;

    public ChangePasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ILogger<ChangePasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Result<ChangePasswordResponse>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Solicitação de alteração de senha para usuário {UserId}", request.UserId);

            // Validar campos
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            {
                return Result<ChangePasswordResponse>.Failure("Senha atual é obrigatória");
            }

            if (string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return Result<ChangePasswordResponse>.Failure("Nova senha é obrigatória");
            }

            // Validar força da nova senha (mínimo 6 caracteres)
            if (request.NewPassword.Length < 6)
            {
                return Result<ChangePasswordResponse>.Failure("A nova senha deve ter pelo menos 6 caracteres");
            }

            // Buscar usuário
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("Usuário não encontrado: {UserId}", request.UserId);
                return Result<ChangePasswordResponse>.Failure("Usuário não encontrado");
            }

            // Verificar se o usuário está ativo
            if (user.Status != Domain.Entities.UserStatus.Active)
            {
                _logger.LogWarning("Tentativa de alterar senha de usuário inativo: {UserId}", request.UserId);
                return Result<ChangePasswordResponse>.Failure("Usuário inativo");
            }

            // Verificar senha atual
            _logger.LogInformation("Verificando senha atual para usuário {UserId}. Hash no banco: {HashPrefix}...", 
                request.UserId, 
                user.PasswordHash?.Substring(0, Math.Min(20, user.PasswordHash?.Length ?? 0)));
            
            var isPasswordValid = _passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash);
            
            if (!isPasswordValid)
            {
                _logger.LogWarning("Senha atual incorreta para usuário {UserId}. Email: {Email}", 
                    request.UserId, user.Email);
                return Result<ChangePasswordResponse>.Failure("Senha atual incorreta. Verifique se você está usando a senha correta.");
            }
            
            _logger.LogInformation("Senha atual validada com sucesso para usuário {UserId}", request.UserId);

            // Verificar se a nova senha é diferente da atual
            if (_passwordHasher.VerifyPassword(request.NewPassword, user.PasswordHash))
            {
                return Result<ChangePasswordResponse>.Failure("A nova senha deve ser diferente da senha atual");
            }

            // Hash da nova senha
            var hashedPassword = _passwordHasher.HashPassword(request.NewPassword);

            // Atualizar senha
            user.PasswordHash = hashedPassword;
            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("Senha alterada com sucesso para usuário {UserId}", request.UserId);

            var response = new ChangePasswordResponse
            {
                Message = "Senha alterada com sucesso"
            };

            return Result<ChangePasswordResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao alterar senha para usuário {UserId}", request.UserId);
            return Result<ChangePasswordResponse>.Failure("Erro interno do servidor");
        }
    }
}

