using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Pulse8.Application.Auth.Commands;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result<ForgotPasswordResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly ILogger<ForgotPasswordCommandHandler> _logger;

    public ForgotPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IEmailService emailService,
        ILogger<ForgotPasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<ForgotPasswordResponse>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Solicitação de recuperação de senha para {Email}", request.Email);

            // Validar email
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                _logger.LogWarning("Email vazio na solicitação de recuperação de senha");
                return Result<ForgotPasswordResponse>.Failure("Email é obrigatório");
            }

            // Buscar usuário no banco de dados
            var user = await _userRepository.GetByEmailAsync(request.Email);
            
            // Por segurança, sempre retornar sucesso, mesmo que o email não exista
            // Isso previne que atacantes descubram quais emails estão cadastrados
            if (user == null)
            {
                _logger.LogWarning("Tentativa de recuperação de senha para email não cadastrado: {Email}", request.Email);
                // Retornar sucesso mesmo assim para não revelar se o email existe
            }
            else
            {
                _logger.LogInformation("Usuário encontrado para recuperação de senha: {Email}, UserId: {UserId}", 
                    request.Email, user.Id);

                // Gerar nova senha temporária
                var newPassword = GenerateRandomPassword();
                
                // Hash da nova senha
                var hashedPassword = _passwordHasher.HashPassword(newPassword);
                
                // Atualizar senha do usuário
                user.PasswordHash = hashedPassword;
                await _userRepository.UpdateAsync(user, cancellationToken);
                
                _logger.LogInformation("Nova senha gerada e atualizada para usuário {Email}", request.Email);

                // Enviar email com a nova senha
                try
                {
                    var emailSubject = "Recuperação de Senha - Pulse8";
                    var emailBody = $@"
Olá {user.FirstName},

Você solicitou a recuperação de senha da sua conta Pulse8.

Sua nova senha temporária é: {newPassword}

Por favor, faça login com esta senha e altere-a para uma senha de sua escolha assim que possível.

Se você não solicitou esta recuperação de senha, entre em contato com o suporte imediatamente.

Atenciosamente,
Equipe Pulse8
";

                    await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody, isHtml: false);
                    _logger.LogInformation("Email de recuperação de senha enviado com sucesso para {Email}", request.Email);
                }
                catch (Exception emailEx)
                {
                    _logger.LogError(emailEx, "Erro ao enviar email de recuperação de senha para {Email}", request.Email);
                    // Não falhar o processo se o email falhar, apenas logar o erro
                }
            }

            var response = new ForgotPasswordResponse
            {
                Message = "Se o email fornecido estiver cadastrado, você receberá uma nova senha por email."
            };

            _logger.LogInformation("Recuperação de senha processada com sucesso para {Email}", request.Email);
            return Result<ForgotPasswordResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar recuperação de senha para {Email}", request.Email);
            return Result<ForgotPasswordResponse>.Failure("Erro interno do servidor");
        }
    }

    private string GenerateRandomPassword(int length = 12)
    {
        const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lowercase = "abcdefghijklmnopqrstuvwxyz";
        const string numbers = "0123456789";
        const string special = "!@#$%&*";
        const string allChars = uppercase + lowercase + numbers + special;

        var random = new Random();
        var password = new char[length];

        // Garantir pelo menos um caractere de cada tipo
        password[0] = uppercase[random.Next(uppercase.Length)];
        password[1] = lowercase[random.Next(lowercase.Length)];
        password[2] = numbers[random.Next(numbers.Length)];
        password[3] = special[random.Next(special.Length)];

        // Preencher o restante aleatoriamente
        for (int i = 4; i < length; i++)
        {
            password[i] = allChars[random.Next(allChars.Length)];
        }

        // Embaralhar os caracteres
        for (int i = 0; i < length; i++)
        {
            var randomIndex = random.Next(i, length);
            (password[i], password[randomIndex]) = (password[randomIndex], password[i]);
        }

        return new string(password);
    }
}

