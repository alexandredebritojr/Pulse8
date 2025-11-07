using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class Event : SimpleEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int? Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Draft;
    public decimal? TicketPrice { get; set; }
    public string? ImageUrl { get; set; }
    public string? BannerUrl { get; set; }
    public string? Website { get; set; }
    public string? SocialMedia { get; set; }
    
    // Financial fields
    public decimal? TotalBudget { get; set; }
    public decimal? TotalCost { get; set; }
    
    // Foreign Keys
    public Guid OrganizationId { get; set; }
    
    // Navigation properties
    public virtual Organization Organization { get; set; } = null!;
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public virtual ICollection<Revenue> Revenues { get; set; } = new List<Revenue>();
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    public virtual ICollection<Promoter> Promoters { get; set; } = new List<Promoter>();
    public virtual ICollection<Guest> Guests { get; set; } = new List<Guest>();
    public virtual ICollection<MarketingCampaign> MarketingCampaigns { get; set; } = new List<MarketingCampaign>();
    public virtual ICollection<MarketingAsset> MarketingAssets { get; set; } = new List<MarketingAsset>();
    public virtual ICollection<Person> People { get; set; } = new List<Person>();
    public virtual ICollection<EventInvite> EventInvites { get; set; } = new List<EventInvite>();
}

public enum EventStatus
{
    Draft,
    Planning,
    Active,
    Completed,
    Cancelled
}

