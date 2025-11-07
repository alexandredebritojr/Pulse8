using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Auth.Models;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Pulse8.Application.Auth.Commands;

public class GoogleOAuthLoginCommandHandler : IRequestHandler<GoogleOAuthLoginCommand, Result<LoginResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GoogleOAuthLoginCommandHandler> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public GoogleOAuthLoginCommandHandler(
        IUserRepository userRepository,
        IOrganizationRepository organizationRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        IApplicationDbContext context,
        ILogger<GoogleOAuthLoginCommandHandler> logger,
        IHttpClientFactory httpClientFactory)
    {
        _userRepository = userRepository;
        _organizationRepository = organizationRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _context = context;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<Result<LoginResponse>> Handle(GoogleOAuthLoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Tentativa de login OAuth do Google");

            // Validar token do Google (simplificado - em produção, validar o ID token corretamente)
            if (string.IsNullOrEmpty(request.IdToken) && string.IsNullOrEmpty(request.Email))
            {
                return Result<LoginResponse>.Failure("Token ou email do Google é obrigatório");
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

            // Buscar usuário existente por OAuth
            var user = await _userRepository.GetByOAuthAsync("Google", oauthId, cancellationToken);
            
            // Se não encontrou por OAuth, buscar por email
            if (user == null)
            {
                user = await _userRepository.GetByEmailAsync(email, cancellationToken);
                
                // Se encontrou por email e não tem OAuth configurado, adicionar OAuth
                if (user != null && string.IsNullOrEmpty(user.OAuthProvider))
                {
                    user.OAuthProvider = "Google";
                    user.OAuthId = oauthId;
                    user.OAuthEmail = email;
                    if (!string.IsNullOrEmpty(picture) && string.IsNullOrEmpty(user.ProfilePicture))
                    {
                        user.ProfilePicture = picture;
                    }
                    await _userRepository.UpdateAsync(user, cancellationToken);
                }
            }

            // Se ainda não encontrou, retornar erro informando que o usuário precisa se cadastrar
            if (user == null)
            {
                _logger.LogWarning("Usuário não encontrado para OAuth do Google: {Email}", email);
                return Result<LoginResponse>.Failure("USER_NOT_FOUND:Usuário não encontrado. Por favor, faça o cadastro primeiro.");
            }
            else
            {
                // Atualizar último login
                user.LastLoginAt = DateTime.UtcNow;
                if (!string.IsNullOrEmpty(picture) && string.IsNullOrEmpty(user.ProfilePicture))
                {
                    user.ProfilePicture = picture;
                }
                await _userRepository.UpdateAsync(user, cancellationToken);
            }

            // Verificar status
            if (user.Status != UserStatus.Active)
            {
                _logger.LogWarning("Usuário inativo: {Email}", email);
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

            _logger.LogInformation("Login OAuth do Google bem-sucedido para {Email}", email);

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
            _logger.LogError(ex, "Erro ao fazer login OAuth do Google");
            return Result<LoginResponse>.Failure("Erro interno do servidor");
        }
    }
}

