using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class Schedule : SimpleEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Location { get; set; }

    // Foreign Keys
    public Guid EventId { get; set; }

    // Navigation properties
    public virtual Event Event { get; set; } = null!;
}