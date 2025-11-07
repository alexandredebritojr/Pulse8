using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateUserCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Result<Guid>.Failure("User not authenticated.");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
        {
            return Result<Guid>.Failure("User not found.");
        }

        // Verificar se já existe outro usuário com o mesmo email
        var existingUserByEmail = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower() && 
                                    u.Id != request.Id, cancellationToken);

        if (existingUserByEmail != null)
        {
            return Result<Guid>.Failure("Já existe um usuário com este email.");
        }

        // Verificar se o CPF/CNPJ do usuário já existe em outro usuário (se fornecido)
        if (!string.IsNullOrWhiteSpace(request.Document))
        {
            var normalizedDocument = NormalizeDocument(request.Document);
            var usersWithDocuments = await _context.Users
                .Where(u => !string.IsNullOrEmpty(u.Document) && u.Id != request.Id)
                .ToListAsync(cancellationToken);

            var existingUserByDocument = usersWithDocuments
                .FirstOrDefault(u => NormalizeDocument(u.Document) == normalizedDocument);

            if (existingUserByDocument != null)
            {
                return Result<Guid>.Failure("Já existe um usuário cadastrado com este CPF/documento.");
            }
        }

        // Verificar se a organização existe
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == request.OrganizationId, cancellationToken);

        if (organization == null)
        {
            return Result<Guid>.Failure("Organization not found.");
        }

        // Role validation removed - using enum instead

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Email = request.Email;
        user.Phone = request.Phone;
        user.Document = request.Document;
        user.ProfilePicture = request.ProfilePicture;
        
        // Atualizar Status apenas se fornecido
        if (request.Status.HasValue)
        {
            user.Status = request.Status.Value;
        }

        // Atualizar associação com organização
        var userOrganization = await _context.UserOrganizations
            .FirstOrDefaultAsync(uo => uo.UserId == request.Id && 
                                     uo.OrganizationId == request.OrganizationId, cancellationToken);
        
        if (userOrganization != null)
        {
            userOrganization.OrganizationId = request.OrganizationId;
            userOrganization.Type = (UserOrganizationType)request.RoleId; // Convert int to enum
            userOrganization.Status = (UserOrganizationStatus)request.StatusUserOrganization; // Convert int to enum
        }
        else
        {
            // Se não existe, criar nova associação
            var newUserOrganization = new UserOrganization
            {
                UserId = user.Id,
                OrganizationId = request.OrganizationId,
                Type = (UserOrganizationType)request.RoleId,
                Status = (UserOrganizationStatus)request.StatusUserOrganization,
            };
            _context.UserOrganizations.Add(newUserOrganization);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(user.Id);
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

