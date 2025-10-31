using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Commands.UpdateExpense;

public record UpdateExpenseCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
    public Guid EventId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime DueDate { get; init; }
    public string? InvoiceNumber { get; init; }
    public string? Notes { get; init; }
    public Guid? SupplierId { get; init; }
    public ExpenseType Type { get; init; }
    public ExpenseStatus Status { get; init; } = ExpenseStatus.Pending;
}

