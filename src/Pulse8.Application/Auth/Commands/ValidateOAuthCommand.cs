using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Auth.Commands;

public class ValidateGoogleOAuthCommand : IRequest<Result<OAuthUserData>>
{
    public string IdToken { get; set; } = string.Empty;
    public string? AccessToken { get; set; }
    public string? Email { get; set; }
    public string? Name { get; set; }
    public string? Picture { get; set; }
    public string? GivenName { get; set; }
    public string? FamilyName { get; set; }
}

public class OAuthUserData
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Picture { get; set; }
    public string OAuthProvider { get; set; } = string.Empty;
    public string OAuthId { get; set; } = string.Empty;
    public bool UserExists { get; set; }
}

