using Pulse8.Domain.Entities;

namespace Pulse8.Application.Common.Interfaces;

public interface IPromoterRepository
{
    Task<Promoter?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Promoter>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Promoter>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Promoter>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Promoter> AddAsync(Promoter promoter, CancellationToken cancellationToken = default);
    Task UpdateAsync(Promoter promoter, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

