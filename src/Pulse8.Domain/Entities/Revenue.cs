using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class Revenue : SimpleEntity
{
    public string Source { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }

    // Foreign Keys
    public Guid EventId { get; set; }
    public Guid OrganizationId { get; set; }

    // Navigation properties
    public virtual Event Event { get; set; } = null!;
    public virtual Organization Organization { get; set; } = null!;
}