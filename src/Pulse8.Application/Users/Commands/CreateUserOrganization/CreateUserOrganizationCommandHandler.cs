using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Users.Commands.CreateUserOrganization;

public class CreateUserOrganizationCommandHandler : IRequestHandler<CreateUserOrganizationCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateUserOrganizationCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateUserOrganizationCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Result<Guid>.Failure("User not authenticated.");
        }

        // Verificar se o usuário existe
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            return Result<Guid>.Failure("User not found.");
        }

        // Verificar se a organização existe
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == request.OrganizationId, cancellationToken);

        if (organization == null)
        {
            return Result<Guid>.Failure("Organization not found.");
        }

        // Role validation removed - using enum instead

        // Verificar se já existe uma associação para este usuário nesta organização
        var existingAssociation = await _context.UserOrganizations
            .FirstOrDefaultAsync(uo => uo.UserId == request.UserId && 
                                     uo.OrganizationId == request.OrganizationId, cancellationToken);

        if (existingAssociation != null)
        {
            return Result<Guid>.Failure("Este usuário já está associado a esta organização.");
        }

        var userOrganization = new UserOrganization
        {
            UserId = request.UserId,
            OrganizationId = request.OrganizationId,
            Type = (UserOrganizationType)request.RoleId, // Convert int to enum
            Status = UserOrganizationStatus.Active,
        };

        _context.UserOrganizations.Add(userOrganization);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(userOrganization.Id);
    }
}

