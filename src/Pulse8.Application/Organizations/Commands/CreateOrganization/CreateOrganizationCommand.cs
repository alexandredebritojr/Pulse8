using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Organizations.Commands.CreateOrganization;

public record CreateOrganizationCommand : IRequest<Result<Guid>>
{
    public string Name { get; init; } = string.Empty;
    public string Cnpj { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string ZipCode { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}

