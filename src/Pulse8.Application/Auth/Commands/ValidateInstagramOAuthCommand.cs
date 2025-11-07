using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Auth.Commands;

public class ValidateInstagramOAuthCommand : IRequest<Result<OAuthUserData>>
{
    public string AccessToken { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string? Username { get; set; }
    public string? AccountType { get; set; }
}

