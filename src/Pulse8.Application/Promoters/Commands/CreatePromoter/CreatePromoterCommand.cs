using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Promoters.Commands.CreatePromoter;

public record CreatePromoterCommand : IRequest<Result<Guid>>
{
    public Guid EventId { get; init; }
    public Guid UserId { get; init; }
    public string? PromoterCode { get; init; }
    public string? UTMCode { get; init; }
    public decimal CommissionRate { get; init; }
    public decimal? TotalSales { get; init; }
    public Guid? MarketingCampaignId { get; init; }
}

