using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class MarketingCampaignRepository : IRepository<MarketingCampaign>
{
    private readonly IApplicationDbContext _context;

    public MarketingCampaignRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MarketingCampaign?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingCampaigns
            .Include(mc => mc.Event)
            .Include(mc => mc.Promoters)
            .Include(mc => mc.MarketingPosts)
            .FirstOrDefaultAsync(mc => mc.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<MarketingCampaign>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.MarketingCampaigns
            .Include(mc => mc.Event)
            .Include(mc => mc.Promoters)
            .Include(mc => mc.MarketingPosts)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<MarketingCampaign>> FindAsync(Expression<Func<MarketingCampaign, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingCampaigns
            .Include(mc => mc.Event)
            .Include(mc => mc.Promoters)
            .Include(mc => mc.MarketingPosts)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<MarketingCampaign> AddAsync(MarketingCampaign entity, CancellationToken cancellationToken = default)
    {
        _context.MarketingCampaigns.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(MarketingCampaign entity, CancellationToken cancellationToken = default)
    {
        _context.MarketingCampaigns.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.MarketingCampaigns.FindAsync(id);
        if (entity != null)
        {
            _context.MarketingCampaigns.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingCampaigns.AnyAsync(mc => mc.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.MarketingCampaigns.CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<MarketingCampaign, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.MarketingCampaigns.CountAsync(predicate, cancellationToken);
    }
}

