using Microsoft.EntityFrameworkCore;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Organization> Organizations { get; }
    DbSet<User> Users { get; }
    DbSet<UserOrganization> UserOrganizations { get; }
    DbSet<Event> Events { get; }
    DbSet<EventInvite> EventInvites { get; }
    DbSet<MarketingCampaign> MarketingCampaigns { get; }
    DbSet<Promoter> Promoters { get; }
    DbSet<Person> People { get; }
    DbSet<Guest> Guests { get; }
    DbSet<Supplier> Suppliers { get; }
    DbSet<Schedule> Schedules { get; }
    DbSet<MarketingAsset> MarketingAssets { get; }
    DbSet<MarketingPost> MarketingPosts { get; }
    DbSet<Budget> Budgets { get; }
    DbSet<Expense> Expenses { get; }
    DbSet<Revenue> Revenues { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
