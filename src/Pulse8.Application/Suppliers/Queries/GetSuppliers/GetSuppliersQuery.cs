using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Suppliers.Queries.GetSuppliers;

public record GetSuppliersQuery : IRequest<Result<GetSuppliersResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public SupplierStatus? Status { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? SortBy { get; init; } = "Name";
    public bool SortDescending { get; init; } = false;
}

public record GetSuppliersResponse
{
    public List<SupplierDto> Suppliers { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
}

public record SupplierDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? ZipCode { get; init; }
    public string? PixKey { get; init; }
    public string? BankAccount { get; init; }
    public string? Notes { get; init; }
    public SupplierStatus Status { get; init; }
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;
    public int ExpenseCount { get; init; }
    public decimal TotalExpenseAmount { get; init; }
}

