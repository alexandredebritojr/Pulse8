using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class PersonRepository : IRepository<Person>
{
    private readonly ApplicationDbContext _context;

    public PersonRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Person?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.People
            .Include(p => p.Organization)
            .Include(p => p.Event)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Person>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.People
            .Include(p => p.Organization)
            .Include(p => p.Event)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Person>> FindAsync(Expression<Func<Person, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.People
            .Where(predicate)
            .Include(p => p.Organization)
            .Include(p => p.Event)
            .ToListAsync(cancellationToken);
    }

    public async Task<Person> AddAsync(Person entity, CancellationToken cancellationToken = default)
    {
        _context.People.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Person entity, CancellationToken cancellationToken = default)
    {
        _context.People.Update(entity);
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
        return await _context.People
            .AnyAsync(p => p.Id == id , cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.People
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Person, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.People
            .Where(predicate)
            .CountAsync(cancellationToken);
    }
}
