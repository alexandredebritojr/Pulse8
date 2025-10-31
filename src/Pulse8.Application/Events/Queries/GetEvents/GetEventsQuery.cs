using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Events.Queries.GetEvents;

public record GetEventsQuery : IRequest<Result<GetEventsResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public string? Status { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public string? SortBy { get; init; } = "StartDate";
    public bool SortDescending { get; init; } = true;
    
    public EventStatus? GetStatusEnum()
    {
        if (string.IsNullOrEmpty(Status)) return null;
        
        return Status.ToLower() switch
        {
            "draft" => EventStatus.Draft,
            "planning" => EventStatus.Planning,
            "active" => EventStatus.Active,
            "completed" => EventStatus.Completed,
            "cancelled" => EventStatus.Cancelled,
            _ => null
        };
    }
}

public record GetEventsResponse
{
    public List<GetEventById.EventDto> Events { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

