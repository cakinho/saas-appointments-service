using CoreService.Domain.Entities;
using CoreService.Application.Models;

namespace CoreService.Application.Interfaces;

public interface IAvailabilityCacheService
{
    // Data retrieval methods
    Task<ProfessionalAvailabilityRule?> GetAvailabilityRulesAsync(string userId, int dayOfWeek);
    Task<List<ProfessionalService>> GetProfessionalServicesAsync(string userId);
    Task<List<BlockedDate>> GetBlockedDatesAsync(string userId, DateTime date);
    Task<AvailabilityData> GetCachedAvailabilityDataAsync(string userId, DateTime date);
    
    // Cache invalidation methods
    Task InvalidateAvailabilityRulesAsync(string userId);
    Task InvalidateProfessionalServicesAsync(string userId);
    Task InvalidateBlockedDatesAsync(string userId, DateTime date);
    Task InvalidateAllUserDataAsync(string userId);
    
    // Health and monitoring
    Task<CacheHealthStatus> GetHealthStatusAsync();
    CacheMetrics GetMetrics();
}