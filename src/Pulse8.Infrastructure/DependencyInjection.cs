using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Common;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;
using Pulse8.Infrastructure.Persistence.Repositories;
using Pulse8.Infrastructure.Services;

namespace Pulse8.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? configuration["DATABASE_URL"];

        //connectionString += ";SSL Mode=Require;Trust Server Certificate=true;";
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        // Services
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IDateTime, DateTimeService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        
        // Email Service - Usa wrapper para escolher entre SendGrid (recomendado) e SMTP
        // Por padrão usa SendGrid, mas pode ser configurado via Email__Provider=SMTP
        // SendGrid é recomendado porque o Render bloqueia conexões SMTP de saída
        services.AddScoped<IEmailService, EmailServiceWrapper>();
        
        services.AddScoped<IUserRepository, UserRepositoryAdapter>();
        services.AddScoped<IOrganizationRepository, OrganizationRepositoryAdapter>();
        services.AddScoped<IEventInviteRepository, EventInviteRepository>();

        // Repositories
        services.AddScoped<IRepository<Organization>, OrganizationRepository>();
        services.AddScoped<IRepository<User>, UserRepository>();
        services.AddScoped<IRepository<Event>, EventRepository>();
        services.AddScoped<IRepository<Person>, PersonRepository>();
        services.AddScoped<IRepository<Schedule>, ScheduleRepository>();
        services.AddScoped<IRepository<Supplier>, SupplierRepository>();
        services.AddScoped<IRepository<MarketingAsset>, MarketingAssetRepository>();
        services.AddScoped<IRepository<MarketingCampaign>, MarketingCampaignRepository>();
        services.AddScoped<IRepository<MarketingPost>, MarketingPostRepository>();
        services.AddScoped<IRepository<Budget>, BudgetRepository>();
        services.AddScoped<IRepository<Guest>, GuestRepository>();
        services.AddScoped<IRepository<Promoter>, PromoterRepository>();
        services.AddScoped<IRepository<Expense>, ExpenseRepository>();
        services.AddScoped<IRepository<Revenue>, RevenueRepository>();

        // Specific repositories
        services.AddScoped<IPromoterRepository, PromoterRepository>();
        services.AddScoped<IGuestRepository, GuestRepository>();
        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IRevenueRepository, RevenueRepository>();

        return services;
    }
}
