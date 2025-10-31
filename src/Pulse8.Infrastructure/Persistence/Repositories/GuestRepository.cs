using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class GuestRepository : IRepository<Guest>, IGuestRepository
{
    private readonly IApplicationDbContext _context;

    public GuestRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Guests
            .Include(g => g.Event)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Guest>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Guests
            .Include(g => g.Event)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Guest>> FindAsync(Expression<Func<Guest, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Guests
            .Include(g => g.Event)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Guest> AddAsync(Guest guest, CancellationToken cancellationToken = default)
    {
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync(cancellationToken);
        return guest;
    }

    public async Task UpdateAsync(Guest guest, CancellationToken cancellationToken = default)
    {
        _context.Guests.Update(guest);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest != null)
        {
            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Guests.AnyAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Guests.CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Guest, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Guests.CountAsync(predicate, cancellationToken);
    }

    // IGuestRepository specific methods
    public async Task<IEnumerable<Guest>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _context.Guests
            .Include(g => g.Event)
            .Where(g => g.EventId == eventId)
            .ToListAsync(cancellationToken);
    }
}