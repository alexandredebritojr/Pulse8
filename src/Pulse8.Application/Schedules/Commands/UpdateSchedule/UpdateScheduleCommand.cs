using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Schedules.Commands.UpdateSchedule;

public record UpdateScheduleCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public string? Location { get; init; }
}
