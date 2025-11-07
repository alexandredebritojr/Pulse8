using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Events.Commands;

public class CreateEventInviteCommand : IRequest<Result<CreateEventInviteResponse>>
{
    public Guid EventId { get; set; }
    public string? Email { get; set; }
    public string? InviteMessage { get; set; }
    public int ExpiresInDays { get; set; } = 30;
}

public class CreateEventInviteResponse
{
    public Guid InviteId { get; set; }
    public string Token { get; set; } = string.Empty;
    public string InviteUrl { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}



