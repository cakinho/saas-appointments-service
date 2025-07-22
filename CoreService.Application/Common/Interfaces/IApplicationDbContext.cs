using CoreService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Order> Orders { get; }
    DbSet<Client> Clients { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<Catalog> Catalogs { get; }
    DbSet<Commission> Commissions { get; }
    DbSet<CommissionRule> CommissionRules { get; }

    DbSet<T> Set<T>() where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    Task AddAsync<T>(T entity, CancellationToken cancellationToken) where T : class;
}