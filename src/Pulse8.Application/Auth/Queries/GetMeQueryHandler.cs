using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Auth.Models;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Pulse8.Application.Auth.Queries;

public class GetMeQueryHandler : IRequestHandler<GetMeQuery, Result<UserResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<GetMeQueryHandler> _logger;

    public GetMeQueryHandler(IUserRepository userRepository, ILogger<GetMeQueryHandler> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<Result<UserResponse>> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Buscando dados do usuário {UserId}", request.UserId);

            // Buscar usuário no banco de dados
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
            
            if (user == null)
            {
                _logger.LogWarning("Usuário não encontrado: {UserId}", request.UserId);
                return Result<UserResponse>.Failure("Usuário não encontrado");
            }

            // Buscar a primeira organização ativa do usuário
            var userOrganization = user.UserOrganizations?.FirstOrDefault(uo => uo.Status == UserOrganizationStatus.Active);
            
            // Mapear para UserResponse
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

            _logger.LogInformation("Usuário encontrado: {Email}", user.Email);
            return Result<UserResponse>.Success(userResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar usuário {UserId}", request.UserId);
            return Result<UserResponse>.Failure("Erro interno do servidor");
        }
    }
}
