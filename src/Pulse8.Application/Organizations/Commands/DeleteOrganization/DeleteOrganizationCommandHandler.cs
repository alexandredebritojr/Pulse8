using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Organizations.Commands.DeleteOrganization;

public class DeleteOrganizationCommandHandler : IRequestHandler<DeleteOrganizationCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteOrganizationCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeleteOrganizationCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Result<Guid>.Failure("User not authenticated.");
        }

        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

        if (organization == null)
        {
            return Result<Guid>.Failure("Organization not found.");
        }

        // Verificar se há usuários ativos na organização
        var activeUsers = await _context.UserOrganizations
            .CountAsync(uo => uo.OrganizationId == request.Id, cancellationToken);

        if (activeUsers > 0)
        {
            return Result<Guid>.Failure("Não é possível excluir uma organização que possui usuários ativos.");
        }

        // Soft delete
        organization.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(organization.Id);
    }
}

