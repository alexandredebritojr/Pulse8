using Pulse8.Domain.Entities;

namespace Pulse8.Application.Common.Interfaces;

public interface IGuestRepository
{
    Task<Guest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Guest>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Guest>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<Guest> AddAsync(Guest guest, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guest guest, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

