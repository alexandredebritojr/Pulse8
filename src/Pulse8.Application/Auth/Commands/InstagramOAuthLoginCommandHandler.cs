using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Auth.Models;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using Newtonsoft.Json;

namespace Pulse8.Application.Auth.Commands;

public class InstagramOAuthLoginCommandHandler : IRequestHandler<InstagramOAuthLoginCommand, Result<LoginResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<InstagramOAuthLoginCommandHandler> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public InstagramOAuthLoginCommandHandler(
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<InstagramOAuthLoginCommandHandler> logger,
        IHttpClientFactory httpClientFactory)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<Result<LoginResponse>> Handle(InstagramOAuthLoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Tentativa de login OAuth do Instagram");

            if (string.IsNullOrEmpty(request.AccessToken) || string.IsNullOrEmpty(request.UserId))
            {
                return Result<LoginResponse>.Failure("Access token e User ID do Instagram são obrigatórios");
            }

            // Validar token do Instagram e obter informações do usuário
            // Instagram Basic Display API: https://developers.facebook.com/docs/instagram-basic-display-api
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {request.AccessToken}");

            try
            {
                // Obter informações do usuário do Instagram
                var response = await httpClient.GetAsync($"https://graph.instagram.com/{request.UserId}?fields=id,username,account_type", cancellationToken);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Falha ao validar token do Instagram: {StatusCode}", response.StatusCode);
                    return Result<LoginResponse>.Failure("Token do Instagram inválido ou expirado");
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var instagramUser = JsonConvert.DeserializeObject<InstagramUserResponse>(content);

                if (instagramUser == null)
                {
                    return Result<LoginResponse>.Failure("Não foi possível obter informações do Instagram");
                }

                // Usar username como identificador único (Instagram não fornece email)
                string oauthId = instagramUser.Id;
                string username = instagramUser.Username ?? $"instagram_{oauthId}";
                string email = $"{username}@instagram.oauth"; // Email fictício baseado no username

                // Buscar usuário existente por OAuth
                var user = await _userRepository.GetByOAuthAsync("Instagram", oauthId, cancellationToken);
                
                // Se não encontrou por OAuth, buscar por email (caso tenha sido cadastrado manualmente)
                if (user == null)
                {
                    user = await _userRepository.GetByEmailAsync(email, cancellationToken);
                    
                    // Se encontrou por email e não tem OAuth configurado, adicionar OAuth
                    if (user != null && string.IsNullOrEmpty(user.OAuthProvider))
                    {
                        user.OAuthProvider = "Instagram";
                        user.OAuthId = oauthId;
                        user.OAuthEmail = email;
                        await _userRepository.UpdateAsync(user, cancellationToken);
                    }
                }

                // Se ainda não encontrou, retornar erro informando que o usuário precisa se cadastrar
                if (user == null)
                {
                    _logger.LogWarning("Usuário não encontrado para OAuth do Instagram: {OAuthId}", oauthId);
                    return Result<LoginResponse>.Failure("USER_NOT_FOUND:Usuário não encontrado. Por favor, faça o cadastro primeiro.");
                }
                else
                {
                    // Atualizar último login e username se mudou
                    user.LastLoginAt = DateTime.UtcNow;
                    if (user.FirstName != username)
                    {
                        user.FirstName = username;
                    }
                    await _userRepository.UpdateAsync(user, cancellationToken);
                }

                // Verificar status
                if (user.Status != UserStatus.Active)
                {
                    _logger.LogWarning("Usuário inativo: {OAuthId}", oauthId);
                    return Result<LoginResponse>.Failure("Usuário inativo");
                }

                // Buscar organizações do usuário
                var userOrganization = user.UserOrganizations?.FirstOrDefault(uo => uo.Status == UserOrganizationStatus.Active);
                if (userOrganization == null && user.UserOrganizations != null && user.UserOrganizations.Any())
                {
                    userOrganization = user.UserOrganizations.FirstOrDefault();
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

                // Criar lista de organizações
                var userOrganizationsList = new List<UserOrganizationInfo>();
                if (user.UserOrganizations != null && user.UserOrganizations.Any())
                {
                    foreach (var uo in user.UserOrganizations)
                    {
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
                }

                // Gerar token JWT
                var token = _jwtTokenGenerator.GenerateToken(userResponse);
                var expiresAt = DateTime.UtcNow.AddMinutes(60);

                _logger.LogInformation("Login OAuth do Instagram bem-sucedido para {OAuthId}", oauthId);

                var responseObj = new LoginResponse
                {
                    Token = token,
                    ExpiresAt = expiresAt,
                    User = userResponse,
                    UserOrganizations = userOrganizationsList
                };

                return Result<LoginResponse>.Success(responseObj);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Erro ao validar token do Instagram");
                return Result<LoginResponse>.Failure("Erro ao validar token do Instagram");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao fazer login OAuth do Instagram");
            return Result<LoginResponse>.Failure("Erro interno do servidor");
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

