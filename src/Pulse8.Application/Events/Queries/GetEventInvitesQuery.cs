using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Events.Queries;

public class GetEventInvitesQuery : IRequest<Result<GetEventInvitesResponse>>
{
    public Guid EventId { get; set; }
}

public class EventInviteDto
{
    public Guid Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? InviteMessage { get; set; }
    public InviteStatus Status { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedByUserName { get; set; } = string.Empty;
    public string? AcceptedByUserName { get; set; }
    public string InviteUrl { get; set; } = string.Empty;
}

public class GetEventInvitesResponse
{
    public List<EventInviteDto> Invites { get; set; } = new();
}

