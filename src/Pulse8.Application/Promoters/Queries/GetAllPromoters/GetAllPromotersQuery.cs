using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Promoters.Queries.GetAllPromoters;

public record GetAllPromotersQuery : IRequest<Result<GetAllPromotersResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public PromoterStatus? Status { get; init; }
    public Guid? CampaignId { get; init; }
    public string? SortBy { get; init; } = "TotalSales";
    public bool SortDescending { get; init; } = true;
}

public record GetAllPromotersResponse
{
    public List<PromoterDto> Promoters { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public decimal TotalSales { get; init; }
    public decimal TotalCommissions { get; init; }
}

public record PromoterDto
{
    public Guid Id { get; init; }
    public string? PromoterCode { get; init; }
    public string? UTMCode { get; init; }
    public decimal CommissionRate { get; init; }
    public decimal TotalSales { get; init; }
    public decimal TotalCommission { get; init; }
    public PromoterStatus Status { get; init; }
    public Guid EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string UserEmail { get; init; } = string.Empty;
    public string UserPhone { get; init; } = string.Empty;
    public Guid? CampaignId { get; init; }
    public string? CampaignName { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string? CreatedBy { get; init; }
    public string? UpdatedBy { get; init; }
}
