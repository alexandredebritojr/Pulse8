using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Events.Commands;

public class CancelEventInviteCommand : IRequest<Result<CancelEventInviteResponse>>
{
    public Guid InviteId { get; set; }
}

public class CancelEventInviteResponse
{
    public string Message { get; set; } = string.Empty;
}



