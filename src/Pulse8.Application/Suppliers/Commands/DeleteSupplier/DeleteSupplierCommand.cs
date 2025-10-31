using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Suppliers.Commands.DeleteSupplier;

public record DeleteSupplierCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
}

