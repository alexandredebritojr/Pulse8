using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Finance.DTOs;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.Queries.GetAllExpenses;

public record GetAllExpensesQuery : IRequest<Result<GetAllExpensesResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public ExpenseStatus? Status { get; init; }
    public ExpenseType? Type { get; init; }
    public Guid? SupplierId { get; init; }
    public Guid? EventId { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public string? SortBy { get; init; } = "DueDate";
    public bool SortDescending { get; init; } = false;
}

public record GetAllExpensesResponse
{
    public List<ExpenseDto> Expenses { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal PaidAmount { get; init; }
    public decimal PendingAmount { get; init; }
}

