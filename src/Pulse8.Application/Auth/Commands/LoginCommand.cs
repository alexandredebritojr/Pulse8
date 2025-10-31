using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Auth.Models;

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
}
