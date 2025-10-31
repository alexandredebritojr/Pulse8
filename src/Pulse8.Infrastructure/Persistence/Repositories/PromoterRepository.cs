using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using System.Linq.Expressions;

namespace Pulse8.Infrastructure.Persistence.Repositories;

public class PromoterRepository : IRepository<Promoter>, IPromoterRepository
{
    private readonly IApplicationDbContext _context;

    public PromoterRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Promoter?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Promoters
            .Include(p => p.User)
            .Include(p => p.Event)
            .Include(p => p.MarketingCampaign)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Promoter>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Promoters
            .Include(p => p.User)
            .Include(p => p.Event)
            .Include(p => p.MarketingCampaign)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Promoter>> FindAsync(Expression<Func<Promoter, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Promoters
            .Include(p => p.User)
            .Include(p => p.Event)
            .Include(p => p.MarketingCampaign)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Promoter> AddAsync(Promoter promoter, CancellationToken cancellationToken = default)
    {
        _context.Promoters.Add(promoter);
        await _context.SaveChangesAsync(cancellationToken);
        return promoter;
    }

    public async Task UpdateAsync(Promoter promoter, CancellationToken cancellationToken = default)
    {
        _context.Promoters.Update(promoter);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var promoter = await _context.Promoters.FindAsync(id);
        if (promoter != null)
        {
            _context.Promoters.Remove(promoter);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Promoters.AnyAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Promoters.CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<Promoter, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Promoters.CountAsync(predicate, cancellationToken);
    }

    // IPromoterRepository specific methods
    public async Task<IEnumerable<Promoter>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _context.Promoters
            .Include(p => p.User)
            .Include(p => p.Event)
            .Include(p => p.MarketingCampaign)
            .Where(p => p.EventId == eventId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Promoter>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Promoters
            .Include(p => p.User)
            .Include(p => p.Event)
            .Include(p => p.MarketingCampaign)
            .Where(p => p.UserId == userId)
            .ToListAsync(cancellationToken);
    }
}