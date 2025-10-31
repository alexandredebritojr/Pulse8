using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Finance.Commands.DeleteRevenue;

public class DeleteRevenueCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
}
