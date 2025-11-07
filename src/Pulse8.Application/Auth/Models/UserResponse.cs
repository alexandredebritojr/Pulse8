using Pulse8.Domain.Entities;

namespace Pulse8.Application.Auth.Models;

public class UserResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid? OrganizationId { get; set; }
    public DateTime? LastLogin { get; set; }
    public int? UserOrganizationType { get; set; } // 0=Admin, 1=Manager, 2=Employee, 3=Promoter
    public string? UserOrganizationTypeName { get; set; }
    public string? ProfilePicture { get; set; }
}
