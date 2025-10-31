using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Suppliers.Commands.CreateSupplier;

public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateSupplierCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        // Verificar se a organização existe
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == request.OrganizationId, cancellationToken);

        if (organization == null)
        {
            return Result<Guid>.Failure("Organization not found.");
        }

        // Verificar se já existe um fornecedor com o mesmo documento
        var existingSupplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Document == request.Document && 
                                    s.OrganizationId == request.OrganizationId, cancellationToken);

        if (existingSupplier != null)
        {
            return Result<Guid>.Failure("Já existe um fornecedor com este documento.");
        }

        var supplier = new Supplier
        {
            Name = request.Name,
            Document = request.Document,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            City = request.City,
            State = request.State,
            ZipCode = request.ZipCode,
            PixKey = request.PixKey,
            BankAccount = request.BankAccount,
            Notes = request.Notes,
            Status = SupplierStatus.Active,
            OrganizationId = request.OrganizationId
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(supplier.Id);
    }
}

