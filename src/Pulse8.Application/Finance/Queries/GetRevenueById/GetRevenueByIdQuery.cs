using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Finance.Queries.GetRevenue;

namespace Pulse8.Application.Finance.Queries.GetRevenueById;

public class GetRevenueByIdQuery : IRequest<Result<RevenueDto>>
{
    public Guid Id { get; set; }
}
