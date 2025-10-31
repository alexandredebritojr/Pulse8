using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Suppliers.Queries.GetSuppliers;

namespace Pulse8.Application.Suppliers.Queries.GetSupplierById;

public class GetSupplierByIdQuery : IRequest<Result<SupplierDto>>
{
    public Guid Id { get; set; }
}
