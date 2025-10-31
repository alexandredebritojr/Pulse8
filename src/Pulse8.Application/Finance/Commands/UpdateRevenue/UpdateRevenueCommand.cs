using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Finance.Commands.UpdateRevenue;

public class UpdateRevenueCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }
    public string Source { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public Guid EventId { get; set; }
}
