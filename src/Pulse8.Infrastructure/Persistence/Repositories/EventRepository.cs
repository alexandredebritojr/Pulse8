using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class EventRepository : IRepository<Event>
{
    private readonly ApplicationDbContext _context;

    public EventRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Event?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .Include(e => e.Organization)
            .Include(e => e.Expenses)
            .Include(e => e.Revenues)
            .Include(e => e.Schedules)
            .Include(e => e.Promoters)
            .Include(e => e.Guests)
            .Include(e => e.MarketingCampaigns)
            .Include(e => e.MarketingAssets)
            .Include(e => e.People)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Event>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .Include(e => e.Organization)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Event>> FindAsync(Expression<Func<Event, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .Where(predicate)
            .Include(e => e.Organization)
            .ToListAsync(cancellationToken);
    }

    public async Task<Event> AddAsync(Event entity, CancellationToken cancellationToken = default)
    {
        _context.Events.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Event entity, CancellationToken cancellationToken = default)
    {
        _context.Events.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .AnyAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Event, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .Where(predicate)
            .CountAsync(cancellationToken);
    }
}