using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Schedules.Queries.GetSchedules;

namespace Pulse8.Application.Schedules.Queries.GetScheduleById;

public record GetScheduleByIdQuery : IRequest<Result<ScheduleDto>>
{
    public Guid Id { get; init; }
}
