using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Organizations.Queries.GetOrganizationById;

public record GetOrganizationByIdQuery : IRequest<Result<OrganizationDto>>
{
    public Guid Id { get; init; }
}

public record OrganizationDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Cnpj { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string ZipCode { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string? CreatedBy { get; init; }
    public string? UpdatedBy { get; init; }
    public int UserCount { get; init; }
    public int EventCount { get; init; }
}

