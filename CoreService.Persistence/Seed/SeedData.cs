using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Persistence.Seed;

public static class SeedData
{
    public static void Inicializar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserBarber>().HasData(
            new UserBarber
            {
                Id = "admin-user-id-fixo",
                Name = "Admin",
                Email = "admin@barbearia.com",
                Phone = "11977770092",
                PasswordHash = "senha123",
                Rules = UserRules.AdminUser,
                BusinessId = "business-test",
                IsMainProfile = true,
                CreatedAt = DateTimeOffset.UtcNow
            }
        );
    }
}