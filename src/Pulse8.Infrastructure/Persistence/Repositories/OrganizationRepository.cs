using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class OrganizationRepository : IRepository<Organization>
{
    private readonly ApplicationDbContext _context;

    public OrganizationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Organization?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .Include(o => o.UserOrganizations)
            .Include(o => o.Events)
            .Include(o => o.People)
            .Include(o => o.Suppliers)
            .Include(o => o.Budgets)
            .Include(o => o.Expenses)
            .Include(o => o.Revenues)
            .Include(o => o.MarketingAssets)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Organization>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .Include(o => o.UserOrganizations)
            .Include(o => o.Events)
            .Include(o => o.People)
            .Include(o => o.Suppliers)
            .Include(o => o.Budgets)
            .Include(o => o.Expenses)
            .Include(o => o.Revenues)
            .Include(o => o.MarketingAssets)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Organization>> FindAsync(System.Linq.Expressions.Expression<Func<Organization, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .Where(predicate)
            .Include(o => o.UserOrganizations)
            .Include(o => o.Events)
            .ToListAsync(cancellationToken);
    }

    public async Task<Organization> AddAsync(Organization entity, CancellationToken cancellationToken = default)
    {
        _context.Organizations.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Organization entity, CancellationToken cancellationToken = default)
    {
        _context.Organizations.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            _context.Organizations.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .AnyAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(System.Linq.Expressions.Expression<Func<Organization, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .Where(predicate)
            .CountAsync(cancellationToken);
    }
}
