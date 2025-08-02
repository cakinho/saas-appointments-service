using CoreService.Application.Common.Interfaces;
using CoreService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Persistence.Context;

public class AppDbContext : DbContext, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<BlockedDate> BlockedDates { get; set; }
    public DbSet<AvailabilityBreak> AvailabilityBreaks { get; set; }
    public DbSet<ProfessionalAvailabilityRule> ProfessionalAvailabilityRules { get; set; }
    public DbSet<ProfessionalService> ProfessionalServices { get; set; }
    public DbSet<ProfessionalPublicLink> ProfessionalPublicLinks { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BlockedDate>(entity =>
        {
            entity.ToTable("BlockedDates");
            
            entity.HasKey(bd => bd.Id);
            
            entity.Property(bd => bd.UserId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(bd => bd.StartDate)
                .IsRequired()
                .HasColumnType("date");
            
            entity.Property(bd => bd.EndDate)
                .IsRequired()
                .HasColumnType("date");
            
            entity.Property(bd => bd.Reason)
                .HasMaxLength(500);
            
            entity.Property(bd => bd.BusinessId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(bd => bd.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");
            
            entity.Property(bd => bd.UpdatedAt)
                .HasColumnName("UpdatedAt");
            
            // Relacionamentos removidos - User e Business não existem mais
            
            // Check constraint
            entity.HasCheckConstraint("CK_BlockedDate_DateRange", "\"StartDate\" <= \"EndDate\"");
        });
        
        modelBuilder.Entity<AvailabilityBreak>(entity =>
        {
            entity.ToTable("AvailabilityBreaks");
            
            entity.HasKey(ab => ab.Id);
            
            entity.Property(ab => ab.AvailabilityRuleId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(ab => ab.BreakStartTime)
                .IsRequired()
                .HasColumnType("time");
            
            entity.Property(ab => ab.BreakEndTime)
                .IsRequired()
                .HasColumnType("time");
            
            entity.Property(ab => ab.BusinessId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(ab => ab.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");
            
            entity.Property(ab => ab.UpdatedAt)
                .HasColumnName("UpdatedAt");
            
            // Relacionamentos removidos - Business não existe mais
            
            // Relacionamento com ProfessionalAvailabilityRule
            entity.HasOne<ProfessionalAvailabilityRule>()
                .WithMany(par => par.AvailabilityBreaks)
                .HasForeignKey(ab => ab.AvailabilityRuleId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Check constraint para validar horários
            entity.HasCheckConstraint("CK_AvailabilityBreak_TimeRange", "\"BreakStartTime\" < \"BreakEndTime\"");
        });
        
        modelBuilder.Entity<ProfessionalAvailabilityRule>(entity =>
        {
            entity.ToTable("ProfessionalAvailabilityRules");
            
            entity.HasKey(par => par.Id);
            
            entity.Property(par => par.UserId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(par => par.DayOfWeek)
                .IsRequired();
            
            entity.Property(par => par.StartTime)
                .IsRequired()
                .HasColumnType("time");
            
            entity.Property(par => par.EndTime)
                .IsRequired()
                .HasColumnType("time");
            
            entity.Property(par => par.Timezone)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("America/Sao_Paulo");
            
            entity.Property(par => par.MinimumNoticeHours)
                .IsRequired()
                .HasDefaultValue(1);
            
            entity.Property(par => par.BusinessId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(par => par.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");
            
            entity.Property(par => par.UpdatedAt)
                .HasColumnName("UpdatedAt");
            
            // Relacionamentos removidos - User e Business não existem mais
            
            // Check constraints
            entity.HasCheckConstraint("CK_ProfessionalAvailabilityRule_DayOfWeek", "\"DayOfWeek\" >= 0 AND \"DayOfWeek\" <= 6");
            entity.HasCheckConstraint("CK_ProfessionalAvailabilityRule_TimeRange", "\"StartTime\" < \"EndTime\"");
            entity.HasCheckConstraint("CK_ProfessionalAvailabilityRule_MinimumNotice", "\"MinimumNoticeHours\" >= 0");
        });
        
        modelBuilder.Entity<ProfessionalService>(entity =>
        {
            entity.ToTable("ProfessionalServices");
            
            entity.HasKey(ps => ps.Id);
            
            entity.Property(ps => ps.ServiceId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(ps => ps.UserId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(ps => ps.BusinessId)
                .IsRequired()
                .HasMaxLength(450);
            
            entity.Property(ps => ps.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");
            
            entity.Property(ps => ps.UpdatedAt)
                .HasColumnName("UpdatedAt");
        });
        
        modelBuilder.Entity<ProfessionalPublicLink>(entity =>
        {
            entity.ToTable("ProfessionalPublicLinks");
            
            entity.HasKey(ppl => ppl.Id);
            
            entity.Property(ppl => ppl.User)
                .IsRequired();
            
            entity.Property(ppl => ppl.BusinessId)
                .IsRequired();
            
            entity.Property(ppl => ppl.LinkToken)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(ppl => ppl.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
            
            entity.Property(ppl => ppl.ExpiresAt)
                .HasColumnType("timestamp with time zone");
            
            entity.Property(ppl => ppl.MaxUses);
            
            entity.Property(ppl => ppl.CurrentUses)
                .IsRequired()
                .HasDefaultValue(0);
            
            entity.Property(ppl => ppl.Settings)
                .IsRequired()
                .HasColumnType("jsonb")
                .HasDefaultValue("{}");
            
            entity.Property(ppl => ppl.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");
            
            entity.Property(ppl => ppl.UpdatedAt)
                .HasColumnName("UpdatedAt");
            
            entity.Property(ppl => ppl.CreatedBy);
            
            // Unique constraint para LinkToken
            entity.HasIndex(ppl => ppl.LinkToken)
                .IsUnique();
        });
        
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.ToTable("Appointments");
            
            entity.HasKey(a => a.Id);
            
            entity.Property(a => a.ClientName)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(a => a.ClientPhone)
                .HasMaxLength(20);
            
            entity.Property(a => a.ClientEmail)
                .HasMaxLength(255);
            
            entity.Property(a => a.DateTime)
                .IsRequired()
                .HasColumnType("timestamp with time zone");
            
            entity.Property(a => a.EndTime)
                .HasColumnType("timestamp with time zone");
            
            entity.Property(a => a.User)
                .IsRequired();
            
            entity.Property(a => a.ServiceId)
                .IsRequired();
            
            entity.Property(a => a.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("agendado");
            
            entity.Property(a => a.BusinessId)
                .IsRequired();
            
            entity.Property(a => a.CreatedAt)
                .IsRequired()
                .HasColumnName("CreatedAt");
            
            entity.Property(a => a.UpdatedAt)
                .HasColumnName("UpdatedAt");
            
            entity.Property(a => a.AwaitingResponseSince)
                .HasColumnType("timestamp with time zone");
            
            entity.Property(a => a.HumanConfirmationDate)
                .HasColumnType("timestamp with time zone");
            
            entity.Property(a => a.RescheduledTo);
            
            entity.Property(a => a.RescheduledFrom);
            
            entity.Property(a => a.Notes)
                .HasColumnType("text");
            
            entity.Property(a => a.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
            
            entity.Property(a => a.ArchivedAt)
                .HasColumnType("timestamp with time zone");
            
            entity.Property(a => a.ArchiveReason)
                .HasMaxLength(50);
            
            entity.Property(a => a.ArchivedBy)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("system");
            
            // Check constraint para status
            entity.HasCheckConstraint("CK_Appointment_Status", 
                "\"Status\" IN ('agendado', 'confirmado', 'realizado', 'cancelado', 'não compareceu', 'nao compareceu', 'reagendado', 'aguardando_resposta_humana')");
            
            // Foreign key constraints para reagendamento
            entity.HasOne<Appointment>()
                .WithMany()
                .HasForeignKey(a => a.RescheduledTo)
                .OnDelete(DeleteBehavior.SetNull);
            
            entity.HasOne<Appointment>()
                .WithMany()
                .HasForeignKey(a => a.RescheduledFrom)
                .OnDelete(DeleteBehavior.SetNull);
        });
        
        // SeedData removido - User e Business não existem mais

        base.OnModelCreating(modelBuilder);
    }

    public async Task AddAsync<T>(T entity, CancellationToken cancellationToken) where T : class
    {
        await Set<T>().AddAsync(entity, cancellationToken);
    }
}