using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class Supplier : SimpleEntity
{
    public string Name { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty; // CNPJ/CPF
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? PixKey { get; set; }
    public string? BankAccount { get; set; }
    public string? Notes { get; set; }
    public SupplierStatus Status { get; set; } = SupplierStatus.Active;
    
    // Foreign Keys
    public Guid OrganizationId { get; set; }
    
    // Navigation properties
    public virtual Organization Organization { get; set; } = null!;
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}

public enum SupplierStatus
{
    Active,
    Inactive,
    Suspended
}

