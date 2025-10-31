using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class User : SimpleEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTime? LastLoginAt { get; set; }
    public string? ProfilePicture { get; set; }
    
    // Navigation properties
    public virtual ICollection<UserOrganization> UserOrganizations { get; set; } = new List<UserOrganization>();
    public virtual ICollection<Promoter> Promoters { get; set; } = new List<Promoter>();
}

public enum UserStatus
{
    Active,
    Inactive,
    Suspended,
    Pending
}

