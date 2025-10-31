using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class Person : SimpleEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public string? PixKey { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? ProfilePicture { get; set; }
    public string? Role { get; set; }
    public PersonStatus Status { get; set; } = PersonStatus.Active;
    
    // Foreign Keys
    public Guid OrganizationId { get; set; }
    public Guid EventId { get; set; }
    
    // Navigation properties
    public virtual Organization Organization { get; set; } = null!;
    public virtual Event Event { get; set; } = null!;
}

public enum PersonStatus
{
    Active,
    Inactive,
    Suspended
}
