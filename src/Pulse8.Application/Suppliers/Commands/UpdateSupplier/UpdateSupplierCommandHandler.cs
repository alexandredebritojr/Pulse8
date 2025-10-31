using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Suppliers.Commands.UpdateSupplier;

public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateSupplierCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == request.Id && 
                                    s.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (supplier == null)
        {
            return Result<Guid>.Failure("Supplier not found.");
        }

        // Verificar se já existe outro fornecedor com o mesmo documento
        var existingSupplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Document == request.Document && 
                                    s.Id != request.Id && 
                                    s.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (existingSupplier != null)
        {
            return Result<Guid>.Failure("Já existe um fornecedor com este documento.");
        }

        // Verificar se a organização existe
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == request.OrganizationId, cancellationToken);

        if (organization == null)
        {
            return Result<Guid>.Failure("Organization not found.");
        }

        supplier.Name = request.Name;
        supplier.Document = request.Document;
        supplier.Email = request.Email;
        supplier.Phone = request.Phone;
        supplier.Address = request.Address;
        supplier.City = request.City;
        supplier.State = request.State;
        supplier.ZipCode = request.ZipCode;
        supplier.PixKey = request.PixKey;
        supplier.BankAccount = request.BankAccount;
        supplier.Notes = request.Notes;
        supplier.Status = request.Status;
        supplier.OrganizationId = request.OrganizationId;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(supplier.Id);
    }
}

