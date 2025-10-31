using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class ScheduleRepository : IRepository<Schedule>
{
    private readonly ApplicationDbContext _context;

    public ScheduleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Schedule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Schedules
            .Include(s => s.Event)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Schedule>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Schedules
            .Include(s => s.Event)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Schedule>> FindAsync(Expression<Func<Schedule, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Schedules
            .Where(predicate)
            .Include(s => s.Event)
            .ToListAsync(cancellationToken);
    }

    public async Task<Schedule> AddAsync(Schedule entity, CancellationToken cancellationToken = default)
    {
        _context.Schedules.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Schedule entity, CancellationToken cancellationToken = default)
    {
        _context.Schedules.Update(entity);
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
        return await _context.Schedules
            .AnyAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Schedules
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Schedule, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Schedules
            .Where(predicate)
            .CountAsync(cancellationToken);
    }
}