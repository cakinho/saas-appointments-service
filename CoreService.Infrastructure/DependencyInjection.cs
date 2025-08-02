using CoreService.Application.Interfaces;
using CoreService.Application.Services;
using CoreService.Domain.Interfaces;
using CoreService.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CoreService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Existing services
        services.AddScoped<IHashService, BcryptHashService>();
        
        // Availability calculation services
        services.AddScoped<IAvailabilityValidationService, AvailabilityValidationService>();
        
        // Register both original and cached services for backward compatibility
        services.AddScoped<AvailabilityCalculationService>();
        services.AddScoped<ITimeSlotGeneratorService, TimeSlotGeneratorService>();
        
        // Register cached services
        services.AddScoped<ICachedTimeSlotGeneratorService, CachedTimeSlotGeneratorService>();
        services.AddScoped<IAvailabilityCalculationService, CachedAvailabilityCalculationService>();
        
        // Register cache service
        services.AddScoped<IAvailabilityCacheService, AvailabilityCacheService>();
        
        // Register slot validation service
        services.AddScoped<ISlotValidationService, SlotValidationService>();
        
        return services;
    }
}