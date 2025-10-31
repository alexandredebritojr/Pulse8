using Pulse8.Domain.Entities;

namespace Pulse8.Application.Finance.DTOs;

public record ExpenseDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime DueDate { get; init; }
    public DateTime? PaidDate { get; init; }
    public ExpenseStatus Status { get; init; }
    public ExpenseType Type { get; init; }
    public string? InvoiceNumber { get; init; }
    public string? Notes { get; init; }
    public Guid EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
    public Guid? SupplierId { get; init; }
    public string? SupplierName { get; init; }
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;
}