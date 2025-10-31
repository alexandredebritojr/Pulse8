using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class RevenueRepository : IRepository<Revenue>, IRevenueRepository
{
    private readonly IApplicationDbContext _context;

    public RevenueRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Revenue?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Revenues
            .Include(r => r.Event)
            .Include(r => r.Organization)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Revenue>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Revenues
            .Include(r => r.Event)
            .Include(r => r.Organization)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Revenue>> FindAsync(Expression<Func<Revenue, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Revenues
            .Include(r => r.Event)
            .Include(r => r.Organization)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Revenue> AddAsync(Revenue revenue, CancellationToken cancellationToken = default)
    {
        _context.Revenues.Add(revenue);
        await _context.SaveChangesAsync(cancellationToken);
        return revenue;
    }

    public async Task UpdateAsync(Revenue revenue, CancellationToken cancellationToken = default)
    {
        _context.Revenues.Update(revenue);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var revenue = await _context.Revenues.FindAsync(id);
        if (revenue != null)
        {
            _context.Revenues.Remove(revenue);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Revenues.AnyAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Revenues.CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Revenue, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Revenues.CountAsync(predicate, cancellationToken);
    }

    // IRevenueRepository specific methods
    public async Task<IEnumerable<Revenue>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _context.Revenues
            .Include(r => r.Event)
            .Include(r => r.Organization)
            .Where(r => r.EventId == eventId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Revenue>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await _context.Revenues
            .Include(r => r.Event)
            .Include(r => r.Organization)
            .Where(r => r.OrganizationId == organizationId)
            .ToListAsync(cancellationToken);
    }
}