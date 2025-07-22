using CoreService.Application.Common.Interfaces;
using CoreService.Domain.Entities;
using CoreService.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Persistence.Context;

public class AppDbContext : DbContext, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Catalog> Catalogs { get; set; }
    public DbSet<Commission> Commissions { get; set; }
    public DbSet<CommissionRule> CommissionRules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).IsRequired();
            entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Rules).IsRequired();
            entity.Property(u => u.CreatedAt).IsRequired();
            entity.Property(u => u.Phone).IsRequired().HasMaxLength(11);
            entity.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(u => u.BusinessId)
                .IsRequired();

            entity.Property(u => u.IsMainProfile)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(u => u.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");

            entity.Property(u => u.UpdatedAt)
                .HasColumnName("UpdatedAt");
            
            
            entity.HasOne(u => u.Business)
                .WithMany()
                .HasForeignKey(u => u.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        modelBuilder.Entity<Plan>(entity =>
        {
            entity.ToTable("Plan");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.MaxProfessionals)
                .IsRequired();

            entity.Property(p => p.MaxService)
                .IsRequired();

            entity.Property(p => p.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");

            entity.Property(p => p.UpdatedAt)
                .HasColumnName("UpdatedAt");
        });

        modelBuilder.Entity<Business>(entity =>
        {
            entity.ToTable("Business");

            entity.HasKey(b => b.Id);

            entity.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(b => b.IsActive)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(b => b.Subdomain)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(b => b.PlanId)
                .IsRequired();

            entity.Property(b => b.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");

            entity.Property(b => b.UpdatedAt)
                .HasColumnName("UpdatedAt");

            entity.HasOne(b => b.Plan)
                .WithMany(p => p.Businesses)
                .HasForeignKey(b => b.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        modelBuilder.Entity<CommissionRule>()
            .HasOne<UserBarber>()
            .WithMany(b => b.CommissionRules)
            .HasForeignKey(cr => cr.UserId);

        modelBuilder.Entity<Commission>()
            .HasOne(c => c.Order)
            .WithMany() // ou .WithOne(p => p.Comissao) se for 1:1
            .HasForeignKey(c => c.OrderId);
        
        modelBuilder.Entity<Order>()
            .HasMany(p => p.OrderItems)
            .WithOne() // ← SEM referência inversa
            .HasForeignKey(i => i.OrderId);

        modelBuilder.Entity<Order>()
            .HasOne(p => p.Client)
            .WithMany()
            .HasForeignKey(p => p.ClientId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Catalog)
            .WithMany()
            .HasForeignKey(i => i.CatalogId);

        modelBuilder.Entity<Catalog>()
            .Property(c => c.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Commission>()
            .Property(c => c.TotalValue)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<CommissionRule>()
            .Property(cr => cr.Percentual)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalCommission)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.CommissionValue)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasColumnType("decimal(18,2)");
        
        // Seed
        SeedData.Inicializar(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    public async Task AddAsync<T>(T entity, CancellationToken cancellationToken) where T : class
    {
        await Set<T>().AddAsync(entity, cancellationToken);
    }
}