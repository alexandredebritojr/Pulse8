using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Auth.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Auth.Commands;

public class LoginCommand : IRequest<Result<LoginResponse>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserResponse User { get; set; } = new();
    public List<UserOrganizationInfo> UserOrganizations { get; set; } = new();
}

public class UserOrganizationInfo
{
    public Guid OrganizationId { get; set; }
    public string OrganizationName { get; set; } = string.Empty;
    public int UserOrganizationType { get; set; } // 0=Admin, 1=Manager, 2=Employee, 3=Promoter
    public string UserOrganizationTypeName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // Active, Inactive, Suspended, Pending
}
