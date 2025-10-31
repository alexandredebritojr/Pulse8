using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Guests.Queries.GetGuests;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Guests.Queries.GetAllGuests;

public record GetAllGuestsQuery : IRequest<Result<GetAllGuestsResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public string? SortBy { get; init; } = "Name";
    public bool SortDescending { get; init; } = false;
}

public record GetAllGuestsResponse
{
    public List<GetGuests.GuestDto> Guests { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public int CheckedInCount { get; init; }
    public int PendingCount { get; init; }
}

