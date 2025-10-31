using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class Guest : SimpleEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Document { get; set; }
    public DateTime? CheckInDate { get; set; }

    // Foreign Keys
    public Guid EventId { get; set; }

    // Navigation properties
    public virtual Event Event { get; set; } = null!;
}

