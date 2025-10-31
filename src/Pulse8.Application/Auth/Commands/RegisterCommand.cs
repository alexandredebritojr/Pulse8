using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Auth.Models;

namespace Pulse8.Application.Auth.Commands;

public class RegisterCommand : IRequest<Result<RegisterResponse>>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string OrganizationName { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
}

public class RegisterResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserResponse User { get; set; } = new();
}
