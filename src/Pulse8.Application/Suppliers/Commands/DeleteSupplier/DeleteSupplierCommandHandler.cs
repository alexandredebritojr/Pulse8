using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Suppliers.Commands.DeleteSupplier;

public class DeleteSupplierCommandHandler : IRequestHandler<DeleteSupplierCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteSupplierCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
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

        // Verificar se o fornecedor está vinculado a alguma despesa
        var hasExpenses = await _context.Expenses
            .AnyAsync(e => e.SupplierId == request.Id, cancellationToken);

        if (hasExpenses)
        {
            return Result<Guid>.Failure("Não é possível excluir um fornecedor que possui despesas vinculadas.");
        }

        // Soft delete
        supplier.Status = Domain.Entities.SupplierStatus.Inactive;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(supplier.Id);
    }
}

