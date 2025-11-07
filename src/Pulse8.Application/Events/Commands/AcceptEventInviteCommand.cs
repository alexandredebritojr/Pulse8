using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Events.Commands;

public class AcceptEventInviteCommand : IRequest<Result<AcceptEventInviteResponse>>
{
    public string Token { get; set; } = string.Empty;
}

public class AcceptEventInviteResponse
{
    public string Message { get; set; } = string.Empty;
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
}



