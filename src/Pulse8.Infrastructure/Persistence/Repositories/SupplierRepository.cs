using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class SupplierRepository : IRepository<Supplier>
{
    private readonly ApplicationDbContext _context;

    public SupplierRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Supplier?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Suppliers
            .Include(s => s.Organization)
            .Include(s => s.Expenses)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Supplier>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Suppliers
            .Include(s => s.Organization)
            .Include(s => s.Expenses)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Supplier>> FindAsync(Expression<Func<Supplier, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Suppliers
            .Where(predicate)
            .Include(s => s.Organization)
            .Include(s => s.Expenses)
            .ToListAsync(cancellationToken);
    }

    public async Task<Supplier> AddAsync(Supplier entity, CancellationToken cancellationToken = default)
    {
        _context.Suppliers.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Supplier entity, CancellationToken cancellationToken = default)
    {
        _context.Suppliers.Update(entity);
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
        return await _context.Suppliers
            .AnyAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Suppliers
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Supplier, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Suppliers
            .Where(predicate)
            .CountAsync(cancellationToken);
    }
}