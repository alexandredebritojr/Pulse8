using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Organizations.Commands.UpdateOrganization;

public class UpdateOrganizationCommandHandler : IRequestHandler<UpdateOrganizationCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateOrganizationCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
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

        // Verificar se já existe outra organização com o mesmo CNPJ
        var existingOrganizationByCnpj = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Cnpj == request.Cnpj && 
                                    o.Id != request.Id, cancellationToken);

        if (existingOrganizationByCnpj != null)
        {
            return Result<Guid>.Failure("Já existe uma organização com este CNPJ.");
        }

        // Nota: Email da organização pode ser duplicado, apenas CNPJ é único

        organization.Name = request.Name;
        organization.Cnpj = request.Cnpj;
        organization.Address = request.Address;
        organization.City = request.City;
        organization.State = request.State;
        organization.ZipCode = request.ZipCode;
        organization.Phone = request.Phone;
        organization.Email = request.Email;
        organization.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(organization.Id);
    }
}

