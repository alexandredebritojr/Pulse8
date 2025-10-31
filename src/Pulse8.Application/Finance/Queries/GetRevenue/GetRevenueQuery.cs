using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.Finance.Queries.GetRevenue;

public class GetRevenueQuery : IRequest<Result<GetRevenueResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string? SearchTerm { get; set; }
    public Guid? EventId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? SortBy { get; set; } = "Date";
    public bool SortDescending { get; set; } = true;
}

public class GetRevenueResponse
{
    public List<RevenueDto> Revenues { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int TotalPages { get; init; }
    public decimal TotalAmount { get; init; }
}

public class RevenueDto
{
    public Guid Id { get; init; }
    public string Source { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime Date { get; init; }
    public string? Reference { get; init; }
    public string? Notes { get; init; }
    public Guid EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;
}
