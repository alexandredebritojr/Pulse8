using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class MarketingAssetRepository : IRepository<MarketingAsset>
{
    private readonly ApplicationDbContext _context;

    public MarketingAssetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MarketingAsset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingAssets
            .Include(ma => ma.Organization)
            .Include(ma => ma.Event)
            .FirstOrDefaultAsync(ma => ma.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<MarketingAsset>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.MarketingAssets
            .Include(ma => ma.Organization)
            .Include(ma => ma.Event)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<MarketingAsset>> FindAsync(Expression<Func<MarketingAsset, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingAssets
            .Where(predicate)
            .Include(ma => ma.Organization)
            .Include(ma => ma.Event)
            .ToListAsync(cancellationToken);
    }

    public async Task<MarketingAsset> AddAsync(MarketingAsset entity, CancellationToken cancellationToken = default)
    {
        _context.MarketingAssets.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(MarketingAsset entity, CancellationToken cancellationToken = default)
    {
        _context.MarketingAssets.Update(entity);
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
        return await _context.MarketingAssets
            .AnyAsync(ma => ma.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.MarketingAssets
            .CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<MarketingAsset, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingAssets
            .Where(predicate)
            .CountAsync(cancellationToken);
    }
}