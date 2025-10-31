using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Suppliers.Commands.UpdateSupplier;

public record UpdateSupplierCommand : IRequest<Result<Guid>>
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
    public SupplierStatus Status { get; init; } = SupplierStatus.Active;
    public Guid OrganizationId { get; init; }
}

