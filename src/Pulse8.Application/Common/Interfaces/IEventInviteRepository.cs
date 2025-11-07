using Pulse8.Domain.Entities;

namespace Pulse8.Application.Common.Interfaces;

public interface IEventInviteRepository
{
    Task<EventInvite?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<EventInvite?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventInvite>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<EventInvite> AddAsync(EventInvite invite, CancellationToken cancellationToken = default);
    Task UpdateAsync(EventInvite invite, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}



