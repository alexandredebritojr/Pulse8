using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Schedules.Commands.CreateSchedule;

public record CreateScheduleCommand : IRequest<Result<Guid>>
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public string? Location { get; init; }
    public Guid EventId { get; init; }
}
