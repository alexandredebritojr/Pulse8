using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class UserOrganization : SimpleEntity
{
    public Guid UserId { get; set; }
    public Guid OrganizationId { get; set; }
    public UserOrganizationType Type { get; set; }
    public UserOrganizationStatus Status { get; set; }
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Organization Organization { get; set; } = null!;
}

public enum UserOrganizationType
{
    Admin,
    Manager,
    Employee,
    Promoter
}

public enum UserOrganizationStatus
{
    Active,
    Inactive,
    Suspended,
    Pending
}
