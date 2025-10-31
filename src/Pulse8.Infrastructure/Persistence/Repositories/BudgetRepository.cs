using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class BudgetRepository : IRepository<Budget>
{
    private readonly IApplicationDbContext _context;

    public BudgetRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Budget?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Budgets
            .Include(b => b.Organization)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Budget>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Budgets
            .Include(b => b.Organization)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Budget>> FindAsync(Expression<Func<Budget, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Budgets
            .Include(b => b.Organization)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Budget> AddAsync(Budget entity, CancellationToken cancellationToken = default)
    {
        _context.Budgets.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Budget entity, CancellationToken cancellationToken = default)
    {
        _context.Budgets.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Budgets.FindAsync(id);
        if (entity != null)
        {
            _context.Budgets.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Budgets.AnyAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Budgets.CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Budget, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Budgets.CountAsync(predicate, cancellationToken);
    }
}

