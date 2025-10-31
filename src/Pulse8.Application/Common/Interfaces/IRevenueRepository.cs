using Pulse8.Domain.Entities;

namespace Pulse8.Application.Common.Interfaces;

public interface IRevenueRepository
{
    Task<Revenue?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Revenue>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Revenue>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Revenue>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<Revenue> AddAsync(Revenue revenue, CancellationToken cancellationToken = default);
    Task UpdateAsync(Revenue revenue, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

