using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class MarketingPost : SimpleEntity
{
    public string Content { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public DateTime? ScheduledDate { get; set; }
    public DateTime? PublishedDate { get; set; }
    public MarketingPostStatus Status { get; set; } = MarketingPostStatus.Draft;

    // Foreign Keys
    public Guid MarketingCampaignId { get; set; }
    
    // Navigation properties
    public virtual MarketingCampaign MarketingCampaign { get; set; } = null!;
}

public enum MarketingPostStatus
{
    Draft,
    Scheduled,
    Published,
    Failed,
    Cancelled
}

