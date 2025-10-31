using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Users.Queries.GetUserOrganizations;

public record GetUserOrganizationsQuery : IRequest<Result<GetUserOrganizationsResponse>>
{
    public Guid? UserId { get; init; }
    public Guid? OrganizationId { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public UserOrganizationStatus? Status { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; } = false;
}
