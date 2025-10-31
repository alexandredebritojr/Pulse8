using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Organizations.Commands.DeleteOrganization;

public record DeleteOrganizationCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}

