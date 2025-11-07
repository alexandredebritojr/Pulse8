using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Promoters.Commands.UpdatePromoter;

public record UpdatePromoterCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; init; }
    public string? PromoterCode { get; init; }
    public string? UTMCode { get; init; }
    public decimal CommissionRate { get; init; }
    public decimal? TotalSales { get; init; }
    public PromoterStatus Status { get; init; } = PromoterStatus.Active;
    public Guid? CampaignId { get; init; }
}

