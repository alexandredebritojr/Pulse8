using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Commands.CreateExpense;

public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateExpenseCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        // Verificar se o evento existe e pertence à organização
        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.EventId && 
                                    e.OrganizationId == _currentUserService.OrganizationId.Value, cancellationToken);

        if (@event == null)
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

        var expense = new Expense
        {
            Title = request.Title,
            Description = request.Description,
            Amount = request.Amount,
            DueDate = request.DueDate,
            Status = ExpenseStatus.Pending,
            InvoiceNumber = request.InvoiceNumber,
            Notes = request.Notes,
            EventId = request.EventId,
            SupplierId = request.SupplierId,
            Type = request.Type,
            OrganizationId = _currentUserService.OrganizationId.Value
        };

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(expense.Id);
    }
}

