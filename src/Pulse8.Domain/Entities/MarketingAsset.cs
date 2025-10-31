using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class MarketingAsset : SimpleEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Type { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string MimeType { get; set; } = string.Empty;

    // Foreign Keys
    public Guid OrganizationId { get; set; }
    public Guid EventId { get; set; }
    
    // Navigation properties
    public virtual Organization Organization { get; set; } = null!;
    public virtual Event Event { get; set; } = null!;
}


