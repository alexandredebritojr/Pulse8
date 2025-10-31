using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class MarketingCampaign : SimpleEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public MarketingCampaignType Type { get; set; }
    public decimal CommissionValue { get; set; }
    public decimal CommissionRate { get; set; }
    public MarketingCampaignStatus Status { get; set; } = MarketingCampaignStatus.Active;
    public string? Notes { get; set; }
    public decimal Budget { get; set; }

    // Foreign Keys
    public Guid EventId { get; set; }
    
    // Navigation properties
    public virtual Event Event { get; set; } = null!;
    public virtual ICollection<Promoter> Promoters { get; set; } = new List<Promoter>();
    public virtual ICollection<MarketingPost> MarketingPosts { get; set; } = new List<MarketingPost>();
}

public enum MarketingCampaignType
{
    SocialMedia,
    Email,
    Print,
    Digital,
    Event,
    Partnership
}

public enum MarketingCampaignStatus
{
    Active,
    Inactive,
    Completed,
    Cancelled,
    Pending
}
