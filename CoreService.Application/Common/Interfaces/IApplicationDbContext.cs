using CoreService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<BlockedDate> BlockedDates { get; }
    DbSet<AvailabilityBreak> AvailabilityBreaks { get; }
    DbSet<ProfessionalAvailabilityRule> ProfessionalAvailabilityRules { get; }
    DbSet<ProfessionalService> ProfessionalServices { get; }
    DbSet<ProfessionalPublicLink> ProfessionalPublicLinks { get; }
    DbSet<Appointment> Appointments { get; }

    DbSet<T> Set<T>() where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    Task AddAsync<T>(T entity, CancellationToken cancellationToken) where T : class;
}