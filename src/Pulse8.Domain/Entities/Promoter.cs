using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class Promoter : SimpleEntity
{
    public string? PromoterCode { get; set; }
    public string? UTMCode { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal TotalSales { get; set; }
    public decimal TotalCommission { get; set; }
    public PromoterStatus Status { get; set; } = PromoterStatus.Active;

    // Foreign Keys
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public Guid? MarketingCampaignId { get; set; }

    // Navigation properties
    public virtual Event Event { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    public virtual MarketingCampaign? MarketingCampaign { get; set; }
}

public enum PromoterStatus
{
    Active,
    Inactive,
    Suspended,
    Pending
}

