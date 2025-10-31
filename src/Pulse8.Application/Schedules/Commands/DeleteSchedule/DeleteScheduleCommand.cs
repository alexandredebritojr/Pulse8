using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Schedules.Commands.DeleteSchedule;

public record DeleteScheduleCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}
