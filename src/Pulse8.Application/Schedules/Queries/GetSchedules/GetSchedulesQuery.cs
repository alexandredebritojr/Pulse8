using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Schedules.Queries.GetSchedules;

public record GetSchedulesQuery : IRequest<Result<GetSchedulesResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public Guid? EventId { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public string? Location { get; init; }
    public string? SortBy { get; init; } = "StartTime";
    public bool SortDescending { get; init; } = false;
}

public record GetSchedulesResponse
{
    public List<ScheduleDto> Schedules { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

public record ScheduleDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public string? Location { get; init; }
    public Guid EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
}
