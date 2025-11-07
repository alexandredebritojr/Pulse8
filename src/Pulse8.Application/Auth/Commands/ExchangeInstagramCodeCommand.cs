using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Auth.Commands;

public class ExchangeInstagramCodeCommand : IRequest<Result<InstagramTokenResponse>>
{
    public string Code { get; set; } = string.Empty;
    public string RedirectUri { get; set; } = string.Empty;
}

public class InstagramTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string? Username { get; set; }
    public string? AccountType { get; set; }
}

