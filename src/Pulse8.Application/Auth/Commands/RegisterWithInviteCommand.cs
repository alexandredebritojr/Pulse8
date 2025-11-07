using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Auth.Models;

namespace Pulse8.Application.Auth.Commands;

public class RegisterWithInviteCommand : IRequest<Result<RegisterResponse>>
{
    public string Token { get; set; } = string.Empty;
    
    // Dados do Usuário
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
}



