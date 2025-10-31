using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class ExpenseRepository : IRepository<Expense>, IExpenseRepository
{
    private readonly IApplicationDbContext _context;

    public ExpenseRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses
            .Include(e => e.Event)
            .Include(e => e.Supplier)
            .Include(e => e.Organization)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Expense>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Expenses
            .Include(e => e.Event)
            .Include(e => e.Supplier)
            .Include(e => e.Organization)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Expense>> FindAsync(Expression<Func<Expense, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses
            .Include(e => e.Event)
            .Include(e => e.Supplier)
            .Include(e => e.Organization)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Expense> AddAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync(cancellationToken);
        return expense;
    }

    public async Task UpdateAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        _context.Expenses.Update(expense);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var expense = await _context.Expenses.FindAsync(id);
        if (expense != null)
        {
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses.AnyAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Expenses.CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Expense, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses.CountAsync(predicate, cancellationToken);
    }

    // IExpenseRepository specific methods
    public async Task<IEnumerable<Expense>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses
            .Include(e => e.Event)
            .Include(e => e.Supplier)
            .Include(e => e.Organization)
            .Where(e => e.EventId == eventId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Expense>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses
            .Include(e => e.Event)
            .Include(e => e.Supplier)
            .Include(e => e.Organization)
            .Where(e => e.OrganizationId == organizationId)
            .ToListAsync(cancellationToken);
    }
}