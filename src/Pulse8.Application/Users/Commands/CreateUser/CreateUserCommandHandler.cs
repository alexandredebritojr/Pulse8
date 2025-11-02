using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace Pulse8.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateUserCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Verificar se a organização existe
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == request.OrganizationId, cancellationToken);

        if (organization == null)
        {
            return Result<Guid>.Failure("Organização não encontrada.");
        }

        // Normalizar documento para comparação (remover pontos, traços e espaços)
        var normalizedDocument = NormalizeDocument(request.Document);

        // Verificar se já existe um usuário com o mesmo documento (CPF)
        if (!string.IsNullOrWhiteSpace(normalizedDocument))
        {
            // Buscar usuários que possam ter o mesmo documento
            // Como a normalização não pode ser feita no SQL, vamos buscar todos os usuários com documentos não vazios
            // e comparar na memória
            var usersWithDocuments = await _context.Users
                .Where(u => !string.IsNullOrEmpty(u.Document))
                .ToListAsync(cancellationToken);

            var existingUserByDocument = usersWithDocuments
                .FirstOrDefault(u => NormalizeDocument(u.Document) == normalizedDocument);

            if (existingUserByDocument != null)
            {
                // Se o email também for diferente, retornar erro de CPF duplicado
                if (existingUserByDocument.Email.ToLower() != request.Email.ToLower())
                {
                    return Result<Guid>.Failure("Já existe um usuário cadastrado com este CPF/documento.");
                }
            }
        }

        // Verificar se já existe um usuário com o mesmo email
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower(), cancellationToken);

        User user;

        if (existingUser != null)
        {
            // Se o documento foi informado e é diferente do documento do usuário existente
            if (!string.IsNullOrWhiteSpace(normalizedDocument) && 
                NormalizeDocument(existingUser.Document) != normalizedDocument)
            {
                return Result<Guid>.Failure("Não é possível alterar o CPF/documento de um usuário existente.");
            }

            // Usuário já existe - verificar se já está associado a esta organização
            var existingUserOrg = await _context.UserOrganizations
                .FirstOrDefaultAsync(uo => uo.UserId == existingUser.Id && 
                                         uo.OrganizationId == request.OrganizationId, cancellationToken);

            if (existingUserOrg != null)
            {
                return Result<Guid>.Failure("Este usuário já está associado a esta organização.");
            }

            // Usuário existe mas não está associado a esta organização
            // Criar apenas o relacionamento UserOrganization
            user = existingUser;
        }
        else
        {
            // Usuário não existe - criar novo usuário
            // Hash da senha
            var passwordHash = HashPassword(request.Password);

            user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = passwordHash,
                Phone = request.Phone,
                Document = request.Document,
                ProfilePicture = request.ProfilePicture,
                Status = UserStatus.Active
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Criar associação com organização
        var userOrganization = new UserOrganization
        {
            UserId = user.Id,
            OrganizationId = request.OrganizationId,
            Type = (UserOrganizationType)request.RoleId, // Convert int to enum
            Status = (UserOrganizationStatus)request.Status, // Convert int to enum
        };

        _context.UserOrganizations.Add(userOrganization);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(user.Id);
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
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

