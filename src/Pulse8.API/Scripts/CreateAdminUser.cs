using Microsoft.AspNetCore.Identity;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Domain.Entities;
using Pulse8.Infrastructure.Persistence;

namespace Pulse8.API.Scripts;

public static class CreateAdminUser
{
    public static async Task CreateAdminUserAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        // Verificar se já existe um usuário admin
        var existingAdmin = await userRepository.GetByEmailAsync("admin@pulse8.com");
        if (existingAdmin != null)
        {
            Console.WriteLine("Usuário admin já existe!");
            return;
        }

        // Criar organização padrão
        var organization = new Organization
        {
            Id = Guid.NewGuid(),
            Name = "Pulse8 Admin",
            Cnpj = "00.000.000/0001-00",
            Email = "admin@pulse8.com",
            Phone = "(11) 99999-9999",
            Address = "Rua Admin, 123",
            City = "São Paulo",
            State = "SP",
            ZipCode = "01234-567"
        };

        context.Organizations.Add(organization);
        await context.SaveChangesAsync(); // Salvar organização primeiro

        var initialPassword = Environment.GetEnvironmentVariable("ADMIN_INITIAL_PASSWORD");
        if (string.IsNullOrWhiteSpace(initialPassword))
        {
            throw new InvalidOperationException(
                "Defina ADMIN_INITIAL_PASSWORD antes de executar a criação do usuário administrador.");
        }

        // Criar usuário admin
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Admin",
            LastName = "Sistema",
            Email = "admin@pulse8.com",
            PasswordHash = passwordHasher.HashPassword(initialPassword),
            Phone = "(11) 99999-9999",
            Document = "000.000.000-00",
            Status = UserStatus.Active
        };

        await userRepository.AddAsync(adminUser);

        // Criar associação com organização (como Admin)
        var userOrganization = new UserOrganization
        {
            UserId = adminUser.Id,
            OrganizationId = organization.Id,
            Type = UserOrganizationType.Admin, // Usar enum em vez de RoleId
            Status = UserOrganizationStatus.Active
        };

        await context.UserOrganizations.AddAsync(userOrganization);
        await context.SaveChangesAsync();

        Console.WriteLine("Usuário admin criado com sucesso!");
        Console.WriteLine("Email: admin@pulse8.com");
    }
}