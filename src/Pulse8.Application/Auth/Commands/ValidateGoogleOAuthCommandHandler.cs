using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Pulse8.Application.Auth.Commands;

public class ValidateGoogleOAuthCommandHandler : IRequestHandler<ValidateGoogleOAuthCommand, Result<OAuthUserData>>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<ValidateGoogleOAuthCommandHandler> _logger;

    public ValidateGoogleOAuthCommandHandler(
        IUserRepository userRepository,
        ILogger<ValidateGoogleOAuthCommandHandler> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<Result<OAuthUserData>> Handle(ValidateGoogleOAuthCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Validando dados OAuth do Google");

            if (string.IsNullOrEmpty(request.IdToken) && string.IsNullOrEmpty(request.Email))
            {
                return Result<OAuthUserData>.Failure("Token ou email do Google é obrigatório");
            }

            // Extrair informações do usuário do ID token
            string email = request.Email ?? string.Empty;
            string oauthId = email; // Por padrão, usar email como ID
            string firstName = request.GivenName ?? request.Name?.Split(' ').FirstOrDefault() ?? string.Empty;
            string lastName = request.FamilyName ?? request.Name?.Split(' ').Skip(1).FirstOrDefault() ?? string.Empty;
            string picture = request.Picture ?? string.Empty;

            // Se tiver ID token, decodificar para obter o sub (ID único do Google)
            if (!string.IsNullOrEmpty(request.IdToken))
            {
                try
                {
                    var parts = request.IdToken.Split('.');
                    if (parts.Length == 3)
                    {
                        var payload = parts[1];
                        // Adicionar padding se necessário
                        switch (payload.Length % 4)
                        {
                            case 2: payload += "=="; break;
                            case 3: payload += "="; break;
                        }
                        var jsonPayload = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(payload));
                        var tokenData = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonPayload);
                        if (tokenData != null && tokenData.ContainsKey("sub"))
                        {
                            oauthId = tokenData["sub"].ToString() ?? email;
                        }
                        if (tokenData != null && tokenData.ContainsKey("email") && string.IsNullOrEmpty(email))
                        {
                            email = tokenData["email"].ToString() ?? string.Empty;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Erro ao decodificar ID token do Google, usando email como fallback");
                }
            }

            // Verificar se usuário existe
            var user = await _userRepository.GetByOAuthAsync("Google", oauthId, cancellationToken);
            if (user == null)
            {
                user = await _userRepository.GetByEmailAsync(email, cancellationToken);
            }

            var oauthData = new OAuthUserData
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Picture = picture,
                OAuthProvider = "Google",
                OAuthId = oauthId,
                UserExists = user != null
            };

            _logger.LogInformation("Validação OAuth concluída. Usuário existe: {UserExists}", oauthData.UserExists);

            return Result<OAuthUserData>.Success(oauthData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar OAuth do Google");
            return Result<OAuthUserData>.Failure("Erro interno do servidor");
        }
    }
}

