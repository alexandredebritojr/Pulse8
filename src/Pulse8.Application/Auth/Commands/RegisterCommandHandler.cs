using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Auth.Models;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Pulse8.Application.Auth.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IOrganizationRepository organizationRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IApplicationDbContext context,
        ILogger<RegisterCommandHandler> logger)
    {
        _userRepository = userRepository;
        _organizationRepository = organizationRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<RegisterResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Tentativa de registro para {Email}", request.Email);

            // Verificar se o email já existe
            var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (existingUser != null)
            {
                _logger.LogWarning("Email já existe: {Email}", request.Email);
                return Result<RegisterResponse>.Failure("Email já está em uso");
            }

            // Criar organização primeiro
            var organization = new Organization
            {
                Id = Guid.NewGuid(),
                Name = request.OrganizationName,
                Cnpj = request.Cnpj,
                Email = request.Email,
                Phone = "",
                Address = "",
                City = "",
                State = "",
                ZipCode = ""
            };

            // Salvar organização no banco primeiro
            await _organizationRepository.AddAsync(organization, cancellationToken);
            _logger.LogInformation("Organização criada: {OrganizationId}", organization.Id);

            // Criar usuário
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Phone = "",
                Document = "",
                Status = UserStatus.Active
            };

            // Salvar usuário no banco
            await _userRepository.AddAsync(user, cancellationToken);
            _logger.LogInformation("Usuário criado: {UserId}", user.Id);

            // Criar associação com organização
            var userOrganization = new UserOrganization
            {
                UserId = user.Id,
                OrganizationId = organization.Id,
                Type = UserOrganizationType.Admin,
                Status = UserOrganizationStatus.Active,
            };

            await _context.UserOrganizations.AddAsync(userOrganization, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // Mapear para UserResponse
            var userResponse = new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Status = user.Status.ToString().ToLower(),
                OrganizationId = organization.Id
            };

            // Gerar token JWT
            var token = _jwtTokenGenerator.GenerateToken(userResponse);
            var expiresAt = DateTime.UtcNow.AddMinutes(60);

            _logger.LogInformation("Usuário registrado com sucesso: {Email}", request.Email);

            var response = new RegisterResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = userResponse
            };

            return Result<RegisterResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao registrar usuário {Email}", request.Email);
            return Result<RegisterResponse>.Failure("Erro interno do servidor");
        }
    }
}
