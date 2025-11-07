using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Auth.Models;
using Pulse8.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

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
            _logger.LogInformation("Tentativa de registro para {UserEmail}", request.UserEmail);

            // Verificar se o email do usuário já existe
            var existingUser = await _userRepository.GetByEmailAsync(request.UserEmail, cancellationToken);
            if (existingUser != null)
            {
                _logger.LogWarning("Email do usuário já existe: {UserEmail}", request.UserEmail);
                return Result<RegisterResponse>.Failure("Email do usuário já está em uso");
            }

            // Verificar se o CPF/CNPJ do usuário já existe (se fornecido)
            if (!string.IsNullOrWhiteSpace(request.Document))
            {
                var normalizedDocument = NormalizeDocument(request.Document);
                var usersWithDocuments = await _context.Users
                    .Where(u => !string.IsNullOrEmpty(u.Document))
                    .ToListAsync(cancellationToken);

                var existingUserByDocument = usersWithDocuments
                    .FirstOrDefault(u => NormalizeDocument(u.Document) == normalizedDocument);

                if (existingUserByDocument != null)
                {
                    _logger.LogWarning("CPF/CNPJ já existe: {Document}", request.Document);
                    return Result<RegisterResponse>.Failure("CPF/CNPJ já está em uso por outro usuário");
                }
            }

            // Verificar se é cadastro de promoter (via invite ou direto)
            var isPromoterRegistration = !string.IsNullOrEmpty(request.UserType) && 
                                        request.UserType.ToLower() == "promoter";

            // Se não for promoter, validar CNPJ da organização
            if (!isPromoterRegistration)
            {
                // Verificar se já existe uma organização com o mesmo CNPJ
                var existingOrgByCnpj = await _context.Organizations
                    .FirstOrDefaultAsync(o => o.Cnpj == request.OrganizationCnpj, cancellationToken);
                if (existingOrgByCnpj != null)
                {
                    _logger.LogWarning("CNPJ já existe: {Cnpj}", request.OrganizationCnpj);
                    return Result<RegisterResponse>.Failure("CNPJ já está em uso");
                }
                // Nota: Email da organização pode ser duplicado, apenas CNPJ é único
            }

            // Criar usuário primeiro (Etapa 1)
            // Se tiver OAuth, não precisa de senha (PasswordHash vazio)
            var passwordHash = string.IsNullOrEmpty(request.Password) 
                ? string.Empty 
                : _passwordHasher.HashPassword(request.Password);
            
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.UserEmail,
                PasswordHash = passwordHash,
                Phone = request.UserPhone ?? string.Empty,
                Document = request.Document ?? string.Empty,
                ProfilePicture = request.ProfilePicture,
                Status = UserStatus.Active,
                // Dados OAuth (se fornecidos)
                OAuthProvider = request.OAuthProvider,
                OAuthId = request.OAuthId,
                OAuthEmail = request.OAuthEmail ?? request.UserEmail
            };

            // Salvar usuário no banco
            await _userRepository.AddAsync(user, cancellationToken);
            _logger.LogInformation("Usuário criado: {UserId}", user.Id);

            Organization? organization = null;
            UserOrganizationType? userOrgType = null;

            if (isPromoterRegistration)
            {
                // Para promoter, verificar se tem organizationId (via invite) ou não (cadastro direto)
                if (request.OrganizationId.HasValue)
                {
                    // Promoter com invite: usar organização existente do invite
                    organization = await _context.Organizations
                        .FirstOrDefaultAsync(o => o.Id == request.OrganizationId!.Value, cancellationToken);
                    
                    if (organization == null)
                    {
                        _logger.LogError("Organização não encontrada: {OrganizationId}", request.OrganizationId);
                        return Result<RegisterResponse>.Failure("Organização do convite não encontrada");
                    }

                    userOrgType = UserOrganizationType.Promoter;
                    _logger.LogInformation("Usando organização existente: {OrganizationId}", organization.Id);
                }
                else
                {
                    // Promoter direto (sem invite): não criar organização nem UserOrganization
                    _logger.LogInformation("Cadastro de promoter direto - sem organização");
                }
            }
            else
            {
                // Criar organização (Etapa 2)
                organization = new Organization
                {
                    Id = Guid.NewGuid(),
                    Name = request.OrganizationName,
                    Cnpj = request.OrganizationCnpj,
                    Email = request.OrganizationEmail,
                    Phone = request.OrganizationPhone ?? string.Empty,
                    Address = request.OrganizationAddress ?? string.Empty,
                    City = request.OrganizationCity ?? string.Empty,
                    State = request.OrganizationState ?? string.Empty,
                    ZipCode = request.OrganizationZipCode ?? string.Empty
                };

                // Salvar organização no banco
                await _organizationRepository.AddAsync(organization, cancellationToken);
                _logger.LogInformation("Organização criada: {OrganizationId}", organization.Id);

                userOrgType = UserOrganizationType.Admin;
            }

            // Criar associação com organização (só se houver organização)
            if (organization != null && userOrgType.HasValue)
            {
                var userOrganization = new UserOrganization
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    OrganizationId = organization.Id,
                    Type = userOrgType.Value,
                    Status = UserOrganizationStatus.Active,
                };

                await _context.UserOrganizations.AddAsync(userOrganization, cancellationToken);
                _logger.LogInformation("UserOrganization criada: {UserOrganizationId}, Tipo: {Type}, Status: Active", 
                    userOrganization.Id, userOrgType.Value);
            }
            else
            {
                _logger.LogInformation("Promoter cadastrado sem organização - UserOrganization não criada");
            }
            
            await _context.SaveChangesAsync(cancellationToken);

            // Mapear para UserResponse
            // Se for promoter, sempre retornar o tipo como Promoter, mesmo sem organização
            int? finalUserOrgType = null;
            string? finalUserOrgTypeName = null;
            
            if (isPromoterRegistration)
            {
                finalUserOrgType = (int)UserOrganizationType.Promoter;
                finalUserOrgTypeName = UserOrganizationType.Promoter.ToString();
            }
            else if (organization != null && userOrgType.HasValue)
            {
                finalUserOrgType = (int)userOrgType.Value;
                finalUserOrgTypeName = userOrgType.Value.ToString();
            }
            
            var userResponse = new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Status = user.Status.ToString().ToLower(),
                OrganizationId = organization?.Id,
                ProfilePicture = user.ProfilePicture,
                UserOrganizationType = finalUserOrgType,
                UserOrganizationTypeName = finalUserOrgTypeName
            };

            // Gerar token JWT
            var token = _jwtTokenGenerator.GenerateToken(userResponse);
            var expiresAt = DateTime.UtcNow.AddMinutes(60);

            _logger.LogInformation("Usuário e organização registrados com sucesso: {UserEmail}", request.UserEmail);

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
            _logger.LogError(ex, "Erro ao registrar usuário {UserEmail}", request.UserEmail);
            return Result<RegisterResponse>.Failure("Erro interno do servidor");
        }
    }

    private static string NormalizeDocument(string? document)
    {
        if (string.IsNullOrWhiteSpace(document))
        {
            return string.Empty;
        }

        // Remover pontos, traços, espaços e barras para comparação
        return document.Replace(".", "")
                      .Replace("-", "")
                      .Replace("/", "")
                      .Replace(" ", "")
                      .Trim();
    }
}
