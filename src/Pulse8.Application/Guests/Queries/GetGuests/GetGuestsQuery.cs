using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Guests.Queries.GetGuests;

public record GetGuestsQuery : IRequest<Result<GetGuestsResponse>>
{
    public Guid EventId { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public string? SortBy { get; init; } = "Name";
    public bool SortDescending { get; init; } = false;
}

public record GetGuestsResponse
{
    public List<GuestDto> Guests { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public int CheckedInCount { get; init; }
    public int PendingCount { get; init; }
}

public record GuestDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
    public DateTime? CheckInDate { get; init; }
    public Guid EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
}

