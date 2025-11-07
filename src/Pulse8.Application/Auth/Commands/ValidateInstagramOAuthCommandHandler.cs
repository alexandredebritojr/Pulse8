using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using Newtonsoft.Json;

namespace Pulse8.Application.Auth.Commands;

public class ValidateInstagramOAuthCommandHandler : IRequestHandler<ValidateInstagramOAuthCommand, Result<OAuthUserData>>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<ValidateInstagramOAuthCommandHandler> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public ValidateInstagramOAuthCommandHandler(
        IUserRepository userRepository,
        ILogger<ValidateInstagramOAuthCommandHandler> logger,
        IHttpClientFactory httpClientFactory)
    {
        _userRepository = userRepository;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<Result<OAuthUserData>> Handle(ValidateInstagramOAuthCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Validando dados OAuth do Instagram");

            if (string.IsNullOrEmpty(request.AccessToken) || string.IsNullOrEmpty(request.UserId))
            {
                return Result<OAuthUserData>.Failure("Access token e User ID do Instagram são obrigatórios");
            }

            // Validar token do Instagram e obter informações do usuário
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {request.AccessToken}");

            try
            {
                // Obter informações do usuário do Instagram
                var response = await httpClient.GetAsync($"https://graph.instagram.com/{request.UserId}?fields=id,username,account_type", cancellationToken);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Falha ao validar token do Instagram: {StatusCode}", response.StatusCode);
                    return Result<OAuthUserData>.Failure("Token do Instagram inválido ou expirado");
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var instagramUser = JsonConvert.DeserializeObject<InstagramUserResponse>(content);

                if (instagramUser == null)
                {
                    return Result<OAuthUserData>.Failure("Não foi possível obter informações do Instagram");
                }

                // Usar username como identificador único (Instagram não fornece email)
                string oauthId = instagramUser.Id;
                string username = instagramUser.Username ?? request.Username ?? $"instagram_{oauthId}";
                string email = $"{username}@instagram.oauth"; // Email fictício baseado no username

                // Verificar se usuário já existe
                var user = await _userRepository.GetByOAuthAsync("Instagram", oauthId, cancellationToken);
                
                // Se não encontrou por OAuth, verificar por email
                if (user == null)
                {
                    user = await _userRepository.GetByEmailAsync(email, cancellationToken);
                }

                var oauthData = new OAuthUserData
                {
                    Email = email,
                    FirstName = username,
                    LastName = string.Empty, // Instagram não fornece sobrenome
                    Picture = null, // Instagram Basic Display API não fornece foto de perfil diretamente
                    OAuthProvider = "Instagram",
                    OAuthId = oauthId,
                    UserExists = user != null
                };

                _logger.LogInformation("Validação OAuth do Instagram concluída. Usuário existe: {UserExists}", oauthData.UserExists);

                return Result<OAuthUserData>.Success(oauthData);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Erro ao validar token do Instagram");
                return Result<OAuthUserData>.Failure("Erro ao validar token do Instagram");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar dados OAuth do Instagram");
            return Result<OAuthUserData>.Failure("Erro interno do servidor");
        }
    }

    private class InstagramUserResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("username")]
        public string? Username { get; set; }

        [JsonProperty("account_type")]
        public string? AccountType { get; set; }
    }
}

