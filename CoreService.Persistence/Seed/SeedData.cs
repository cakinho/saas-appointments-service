using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Persistence.Seed;

public static class SeedData
{
    public static void Inicializar(ModelBuilder modelBuilder)
    {
        // Plan fixo
        modelBuilder.Entity<Plan>().HasData(
            new Plan("plan-basic", new DateTimeOffset(2025, 07, 22, 12, 0, 0, TimeSpan.Zero))
            {
                Name = "Basic",
                MaxProfessionals = 5,
                MaxService = 10,
                UpdatedAt = null
            }
        );

        // Business fixo referenciando o plan acima
        modelBuilder.Entity<Business>().HasData(
            new Business("business-test", new DateTimeOffset(2025, 07, 22, 12, 0, 0, TimeSpan.Zero))
            {
                Name = "Barbearia Teste",
                IsActive = true,
                Subdomain = "barbearia-teste",
                PlanId = "plan-basic",
                UpdatedAt = null
            }
        );

        // Usuário fixo referenciando business acima
        modelBuilder.Entity<User>().HasData(
            new User("admin-user-id-fixo", new DateTimeOffset(2025, 07, 22, 12, 0, 0, TimeSpan.Zero))
            {
                Name = "Admin",
                Email = "admin@barbearia.com",
                Phone = "11977770092",
                PasswordHash = "senha123",
                Rules = UserRules.AdminUser,
                BusinessId = "business-test",
                IsMainProfile = true,
                IsActive = true
            }
        );
    }
}