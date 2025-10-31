using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class Expense : SimpleEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? PaidDate { get; set; }
    public ExpenseStatus Status { get; set; } = ExpenseStatus.Pending;
    public string? InvoiceNumber { get; set; }
    public string? Notes { get; set; }
    public ExpenseType Type { get; set; } = ExpenseType.Other;

    // Foreign Keys
    public Guid EventId { get; set; }
    public Guid? SupplierId { get; set; }
    public Guid OrganizationId { get; set; }

    // Navigation properties
    public virtual Event Event { get; set; } = null!;
    public virtual Supplier? Supplier { get; set; }
    public virtual Organization Organization { get; set; } = null!;
}

public enum ExpenseStatus
{
    Pending,
    Paid,
    Overdue,
    Cancelled
}

public enum ExpenseType
{
    Venue,
    Catering,
    Equipment,
    Marketing,
    Staff,
    Transportation,
    Other
}

