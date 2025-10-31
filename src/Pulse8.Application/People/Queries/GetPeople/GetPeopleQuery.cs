using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.People.Queries.GetPeople;

public record GetPeopleQuery : IRequest<Result<GetPeopleResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public Guid? EventId { get; init; }
    public string? Status { get; init; }
    public string? Role { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? SortBy { get; init; } = "FirstName";
    public bool SortDescending { get; init; } = false;
}

public record GetPeopleResponse
{
    public List<PeopleDto> People { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

public record PeopleDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
    public string? PixKey { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? ZipCode { get; init; }
    public DateTime? BirthDate { get; init; }
    public string? ProfilePicture { get; init; }
    public string? Role { get; init; }
    public string Status { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;
    public Guid EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
}
