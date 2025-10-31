using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Finance.Commands.UpdateExpense;

public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateExpenseCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (expense == null)
        {
            return Result<Guid>.Failure("Expense not found.");
        }

        // Verificar se o evento existe
        var eventEntity = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.EventId && 
                                    e.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (eventEntity == null)
        {
            return Result<Guid>.Failure("Event not found.");
        }

        // Verificar se o fornecedor existe (se fornecido)
        if (request.SupplierId.HasValue)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == request.SupplierId.Value && 
                                        s.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

            if (supplier == null)
            {
                return Result<Guid>.Failure("Supplier not found.");
            }
        }

        expense.EventId = request.EventId;
        expense.Title = request.Title;
        expense.Description = request.Description;
        expense.Amount = request.Amount;
        expense.DueDate = request.DueDate;
        expense.Status = request.Status;
        expense.InvoiceNumber = request.InvoiceNumber;
        expense.Notes = request.Notes;
        expense.SupplierId = request.SupplierId;
        expense.Type = request.Type;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(expense.Id);
    }
}

