using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Auth.Models;

namespace Pulse8.Application.Auth.Commands;

public class GoogleOAuthLoginCommand : IRequest<Result<LoginResponse>>
{
    public string IdToken { get; set; } = string.Empty;
    public string? AccessToken { get; set; }
    public string? Email { get; set; }
    public string? Name { get; set; }
    public string? Picture { get; set; }
    public string? GivenName { get; set; }
    public string? FamilyName { get; set; }
}

public class InstagramOAuthLoginCommand : IRequest<Result<LoginResponse>>
{
    public string AccessToken { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string? Username { get; set; }
    public string? AccountType { get; set; }
}

