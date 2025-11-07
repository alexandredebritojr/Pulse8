using MediatR;
using Pulse8.Application.Common.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;

namespace Pulse8.Application.Auth.Commands;

public class ExchangeInstagramCodeCommandHandler : IRequestHandler<ExchangeInstagramCodeCommand, Result<InstagramTokenResponse>>
{
    private readonly ILogger<ExchangeInstagramCodeCommandHandler> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public ExchangeInstagramCodeCommandHandler(
        ILogger<ExchangeInstagramCodeCommandHandler> logger,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<Result<InstagramTokenResponse>> Handle(ExchangeInstagramCodeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Trocando código do Instagram por access token");

            if (string.IsNullOrEmpty(request.Code) || string.IsNullOrEmpty(request.RedirectUri))
            {
                return Result<InstagramTokenResponse>.Failure("Código e Redirect URI são obrigatórios");
            }

            var appId = _configuration["OAuth:Instagram:AppId"];
            var appSecret = _configuration["OAuth:Instagram:AppSecret"];

            if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(appSecret))
            {
                _logger.LogError("Instagram App ID ou App Secret não configurado");
                return Result<InstagramTokenResponse>.Failure("Configuração do Instagram não encontrada");
            }

            var httpClient = _httpClientFactory.CreateClient();

            // Trocar código por access token
            var tokenRequest = new
            {
                client_id = appId,
                client_secret = appSecret,
                grant_type = "authorization_code",
                redirect_uri = request.RedirectUri,
                code = request.Code
            };

            var tokenRequestContent = new StringContent(
                JsonConvert.SerializeObject(tokenRequest),
                Encoding.UTF8,
                "application/x-www-form-urlencoded"
            );

            var tokenResponse = await httpClient.PostAsync(
                "https://api.instagram.com/oauth/access_token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "client_id", appId },
                    { "client_secret", appSecret },
                    { "grant_type", "authorization_code" },
                    { "redirect_uri", request.RedirectUri },
                    { "code", request.Code }
                }),
                cancellationToken
            );

            if (!tokenResponse.IsSuccessStatusCode)
            {
                var errorContent = await tokenResponse.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning("Falha ao trocar código por token: {StatusCode} - {Error}", tokenResponse.StatusCode, errorContent);
                return Result<InstagramTokenResponse>.Failure("Erro ao trocar código por token do Instagram");
            }

            var tokenContent = await tokenResponse.Content.ReadAsStringAsync(cancellationToken);
            var tokenData = JsonConvert.DeserializeObject<InstagramTokenData>(tokenContent);

            if (tokenData == null || string.IsNullOrEmpty(tokenData.AccessToken) || string.IsNullOrEmpty(tokenData.UserId))
            {
                return Result<InstagramTokenResponse>.Failure("Resposta inválida do Instagram");
            }

            // Obter informações do usuário usando o access token
            string? username = null;
            string? accountType = null;
            
            try
            {
                var userInfoResponse = await httpClient.GetAsync(
                    $"https://graph.instagram.com/{tokenData.UserId}?fields=id,username,account_type&access_token={tokenData.AccessToken}",
                    cancellationToken
                );

                if (userInfoResponse.IsSuccessStatusCode)
                {
                    var userInfoContent = await userInfoResponse.Content.ReadAsStringAsync(cancellationToken);
                    var userInfo = JsonConvert.DeserializeObject<InstagramUserInfo>(userInfoContent);
                    if (userInfo != null)
                    {
                        username = userInfo.Username;
                        accountType = userInfo.AccountType;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Não foi possível obter informações adicionais do usuário do Instagram");
                // Continuar mesmo se não conseguir obter informações adicionais
            }

            _logger.LogInformation("Token do Instagram obtido com sucesso para usuário {UserId}", tokenData.UserId);

            var response = new InstagramTokenResponse
            {
                AccessToken = tokenData.AccessToken,
                UserId = tokenData.UserId,
                Username = username,
                AccountType = accountType
            };

            return Result<InstagramTokenResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao trocar código do Instagram por token");
            return Result<InstagramTokenResponse>.Failure("Erro interno do servidor");
        }
    }

    private class InstagramTokenData
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonProperty("user_id")]
        public string UserId { get; set; } = string.Empty;
    }

    private class InstagramUserInfo
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("username")]
        public string? Username { get; set; }

        [JsonProperty("account_type")]
        public string? AccountType { get; set; }
    }
}

