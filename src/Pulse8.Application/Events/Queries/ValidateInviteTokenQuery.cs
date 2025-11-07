using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Events.Queries;

public class ValidateInviteTokenQuery : IRequest<Result<ValidateInviteTokenResponse>>
{
    public string Token { get; set; } = string.Empty;
}

public class ValidateInviteTokenResponse
{
    public Guid InviteId { get; set; }
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string EventDescription { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; }
    public string OrganizationName { get; set; } = string.Empty;
    public string? InviteMessage { get; set; }
    public string? InvitedEmail { get; set; } // Email do convidado (opcional)
    public DateTime ExpiresAt { get; set; }
    public bool IsExpired { get; set; }
    public bool IsAccepted { get; set; }
    public bool IsCancelled { get; set; }
}


