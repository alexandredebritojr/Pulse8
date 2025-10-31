using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities
{
    public class Budget : SimpleEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public decimal Spent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public BudgetStatus Status { get; set; } = BudgetStatus.Active;
        public Guid OrganizationId { get; set; }
        
        // Navigation properties
        public virtual Organization Organization { get; set; } = null!;
    }

    public enum BudgetStatus
    {
        Active,
        Inactive,
        Completed,
        Cancelled
    }
}


