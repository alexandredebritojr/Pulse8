using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Organizations.Commands.CreateOrganization;

public class CreateOrganizationCommandHandler : IRequestHandler<CreateOrganizationCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateOrganizationCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
    {
        // Verificar se já existe uma organização com o mesmo CNPJ
        var existingOrganizationByCnpj = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Cnpj == request.Cnpj, cancellationToken);

        if (existingOrganizationByCnpj != null)
        {
            return Result<Guid>.Failure("Já existe uma organização com este CNPJ.");
        }

        // Nota: Email da organização pode ser duplicado, apenas CNPJ é único

        var organization = new Organization
        {
            Name = request.Name,
            Cnpj = request.Cnpj,
            Address = request.Address,
            City = request.City,
            State = request.State,
            ZipCode = request.ZipCode,
            Phone = request.Phone,
            Email = request.Email,
            IsActive = true
        };

        _context.Organizations.Add(organization);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(organization.Id);
    }
}

