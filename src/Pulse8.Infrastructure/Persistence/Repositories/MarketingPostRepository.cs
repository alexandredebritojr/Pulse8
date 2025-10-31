using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class MarketingPostRepository : IRepository<MarketingPost>
{
    private readonly IApplicationDbContext _context;

    public MarketingPostRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MarketingPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingPosts
            .Include(mp => mp.MarketingCampaign)
            .FirstOrDefaultAsync(mp => mp.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<MarketingPost>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.MarketingPosts
            .Include(mp => mp.MarketingCampaign)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<MarketingPost>> FindAsync(Expression<Func<MarketingPost, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingPosts
            .Include(mp => mp.MarketingCampaign)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<MarketingPost> AddAsync(MarketingPost entity, CancellationToken cancellationToken = default)
    {
        _context.MarketingPosts.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(MarketingPost entity, CancellationToken cancellationToken = default)
    {
        _context.MarketingPosts.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.MarketingPosts.FindAsync(id);
        if (entity != null)
        {
            _context.MarketingPosts.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingPosts.AnyAsync(mp => mp.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.MarketingPosts.CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<MarketingPost, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingPosts.CountAsync(predicate, cancellationToken);
    }
}

