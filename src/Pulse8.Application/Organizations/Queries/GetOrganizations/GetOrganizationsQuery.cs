using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Organizations.Queries.GetOrganizations;

public record GetOrganizationsQuery : IRequest<Result<GetOrganizationsResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public bool? IsActive { get; init; }
    public string? SortBy { get; init; } = "Name";
    public bool SortDescending { get; init; } = false;
}

public record GetOrganizationsResponse
{
    public List<GetOrganizationById.OrganizationDto> Organizations { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

