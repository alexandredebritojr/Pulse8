using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class EventInviteRepository : IEventInviteRepository
{
    private readonly ApplicationDbContext _context;

    public EventInviteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EventInvite?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.EventInvites
            .Include(e => e.Event)
            .Include(e => e.Organization)
            .Include(e => e.CreatedBy)
            .Include(e => e.AcceptedBy)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<EventInvite?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await _context.EventInvites
            .Include(e => e.Event)
            .ThenInclude(e => e!.Organization)
            .Include(e => e.Organization)
            .Include(e => e.CreatedBy)
            .Include(e => e.AcceptedBy)
            .FirstOrDefaultAsync(e => e.Token == token, cancellationToken);
    }

    public async Task<IEnumerable<EventInvite>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _context.EventInvites
            .Include(e => e.CreatedBy)
            .Include(e => e.AcceptedBy)
            .Where(e => e.EventId == eventId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<EventInvite> AddAsync(EventInvite invite, CancellationToken cancellationToken = default)
    {
        _context.EventInvites.Add(invite);
        await _context.SaveChangesAsync(cancellationToken);
        return invite;
    }

    public async Task UpdateAsync(EventInvite invite, CancellationToken cancellationToken = default)
    {
        invite.UpdatedAt = DateTime.UtcNow;
        _context.EventInvites.Update(invite);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.EventInvites
            .AnyAsync(e => e.Id == id, cancellationToken);
    }
}



