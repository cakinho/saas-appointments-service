using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using CoreService.Application.Interfaces;
using CoreService.Application.Common.Interfaces;
using CoreService.Application.Common.Utilities;
using CoreService.Application.Models;
using CoreService.Domain.Entities;

namespace CoreService.Application.Services;

/// <summary>
/// Implementation of cache service for availability data with Redis fallback strategy
/// </summary>
public class AvailabilityCacheService : IAvailabilityCacheService
{
    private readonly IDistributedCache _distributedCache;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<AvailabilityCacheService> _logger;
    private readonly CacheMetrics _metrics;

    // Cache TTL configuration
    private static readonly TimeSpan RulesCacheTTL = TimeSpan.FromHours(2);
    private static readonly TimeSpan ServicesCacheTTL = TimeSpan.FromHours(1);
    private static readonly TimeSpan BlockedDatesCacheTTL = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan CombinedDataCacheTTL = TimeSpan.FromMinutes(15);

    // JSON serialization options
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public AvailabilityCacheService(
        IDistributedCache distributedCache,
        IApplicationDbContext context,
        ILogger<AvailabilityCacheService> logger)
    {
        _distributedCache = distributedCache ?? throw new ArgumentNullException(nameof(distributedCache));
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _metrics = new CacheMetrics();
    }

    public async Task<ProfessionalAvailabilityRule?> GetAvailabilityRulesAsync(string userId, int dayOfWeek)
    {
        var key = CacheKeyGenerator.GenerateRulesKey(userId, dayOfWeek);
        
        return await GetWithFallbackAsync(
            key,
            RulesCacheTTL,
            async () => await _context.ProfessionalAvailabilityRules
                .FirstOrDefaultAsync(r => r.UserId == userId && r.DayOfWeek == dayOfWeek));
    }

    public async Task<List<ProfessionalService>> GetProfessionalServicesAsync(string userId)
    {
        var key = CacheKeyGenerator.GenerateServicesKey(userId);
        
        return await GetWithFallbackAsync(
            key,
            ServicesCacheTTL,
            async () => await _context.ProfessionalServices
                .Where(s => s.UserId == userId)
                .ToListAsync()) ?? new List<ProfessionalService>();
    }

    public async Task<List<BlockedDate>> GetBlockedDatesAsync(string userId, DateTime date)
    {
        var key = CacheKeyGenerator.GenerateBlockedDatesKey(userId, date);
        
        return await GetWithFallbackAsync(
            key,
            BlockedDatesCacheTTL,
            async () => await _context.BlockedDates
                .Where(bd => bd.UserId == userId && bd.StartDate.Date <= date.Date && bd.EndDate.Date >= date.Date)
                .ToListAsync()) ?? new List<BlockedDate>();
    }

    public async Task<AvailabilityData> GetCachedAvailabilityDataAsync(string userId, DateTime date)
    {
        var key = CacheKeyGenerator.GenerateCombinedDataKey(userId, date);
        
        var cachedData = await GetWithFallbackAsync(
            key,
            CombinedDataCacheTTL,
            async () =>
            {
                var dayOfWeek = (int)date.DayOfWeek;
                
                // Execute queries sequentially to avoid DbContext concurrency issues
                var availabilityRule = await _context.ProfessionalAvailabilityRules
                    .FirstOrDefaultAsync(r => r.UserId == userId && r.DayOfWeek == dayOfWeek);
                
                var services = await _context.ProfessionalServices
                    .Where(s => s.UserId == userId)
                    .ToListAsync();
                
                var blockedDates = await _context.BlockedDates
                    .Where(bd => bd.UserId == userId && bd.StartDate.Date <= date.Date && bd.EndDate.Date >= date.Date)
                    .ToListAsync();

                return new AvailabilityData
                {
                    UserId = userId,
                    Date = date,
                    AvailabilityRule = availabilityRule,
                    Services = services,
                    BlockedDates = blockedDates,
                    CachedAt = DateTime.UtcNow
                };
            });

        return cachedData ?? new AvailabilityData
        {
            UserId = userId,
            Date = date,
            Services = new List<ProfessionalService>(),
            BlockedDates = new List<BlockedDate>(),
            CachedAt = DateTime.UtcNow
        };
    }

    public async Task InvalidateAvailabilityRulesAsync(string userId)
    {
        // Invalidate all rules for the user (all days of the week)
        for (int dayOfWeek = 0; dayOfWeek <= 6; dayOfWeek++)
        {
            var key = CacheKeyGenerator.GenerateRulesKey(userId, dayOfWeek);
            await RemoveCacheAsync(key);
        }
        
        // Also invalidate combined data
        await InvalidateUserDataPattern(userId);
    }

    public async Task InvalidateProfessionalServicesAsync(string userId)
    {
        var servicesKey = CacheKeyGenerator.GenerateServicesKey(userId);
        await RemoveCacheAsync(servicesKey);
        
        // Also invalidate combined data
        await InvalidateUserDataPattern(userId);
    }

    public async Task InvalidateBlockedDatesAsync(string userId, DateTime date)
    {
        var blockedDateKey = CacheKeyGenerator.GenerateBlockedDatesKey(userId, date);
        await RemoveCacheAsync(blockedDateKey);
        
        var combinedDataKey = CacheKeyGenerator.GenerateCombinedDataKey(userId, date);
        await RemoveCacheAsync(combinedDataKey);
    }

    public async Task InvalidateAllUserDataAsync(string userId)
    {
        // Invalidate all rules
        for (int dayOfWeek = 0; dayOfWeek <= 6; dayOfWeek++)
        {
            var rulesKey = CacheKeyGenerator.GenerateRulesKey(userId, dayOfWeek);
            await RemoveCacheAsync(rulesKey);
        }
        
        // Invalidate services
        var servicesKey = CacheKeyGenerator.GenerateServicesKey(userId);
        await RemoveCacheAsync(servicesKey);
        
        // Invalidate user data patterns
        await InvalidateUserDataPattern(userId);
    }

    public async Task<CacheHealthStatus> GetHealthStatusAsync()
    {
        try
        {
            var testKey = "health_check_" + Guid.NewGuid().ToString("N")[..8];
            var testValue = "ping";
            
            await _distributedCache.SetStringAsync(testKey, testValue, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(5)
            });
            
            var retrievedValue = await _distributedCache.GetStringAsync(testKey);
            await _distributedCache.RemoveAsync(testKey);
            
            var isHealthy = retrievedValue == testValue;
            
            return new CacheHealthStatus
            {
                IsHealthy = isHealthy,
                Status = isHealthy ? "Healthy" : "Unhealthy",
                ResponseTime = TimeSpan.FromMilliseconds(50), // Simple fixed response time
                CheckedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache health check failed");
            
            return new CacheHealthStatus
            {
                IsHealthy = false,
                Status = "Unhealthy",
                ResponseTime = TimeSpan.Zero,
                ErrorMessage = ex.Message,
                CheckedAt = DateTime.UtcNow
            };
        }
    }

    public CacheMetrics GetMetrics()
    {
        return _metrics;
    }

    /// <summary>
    /// Generic method to get data with fallback strategy
    /// </summary>
    private async Task<T?> GetWithFallbackAsync<T>(
        string key,
        TimeSpan ttl,
        Func<Task<T?>> fallbackFunc) where T : class
    {
        try
        {
            var cachedData = await _distributedCache.GetStringAsync(key);
            
            if (cachedData != null)
            {
                _metrics.RecordHit("Cache");
                return JsonSerializer.Deserialize<T>(cachedData, JsonOptions);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache error for key {Key}, falling back to database", key);
        }

        // Cache miss or error - fetch from database
        _metrics.RecordMiss("Cache");
        var result = await fallbackFunc();
        
        // Try to cache the result
        if (result != null)
        {
            _ = Task.Run(async () => await SetCacheAsync(key, result, ttl));
        }
        
        return result;
    }

    /// <summary>
    /// Sets cache data with error handling
    /// </summary>
    private async Task SetCacheAsync<T>(string key, T data, TimeSpan ttl)
    {
        try
        {
            var serializedData = JsonSerializer.Serialize(data, JsonOptions);
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl
            };
            
            await _distributedCache.SetStringAsync(key, serializedData, options);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to set cache for key {Key}", key);
        }
    }

    /// <summary>
    /// Removes cache entry with error handling
    /// </summary>
    private async Task RemoveCacheAsync(string key)
    {
        try
        {
            await _distributedCache.RemoveAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to remove cache for key {Key}", key);
        }
    }

    /// <summary>
    /// Invalidates user data patterns (simplified approach)
    /// </summary>
    private async Task InvalidateUserDataPattern(string userId)
    {
        // For simplicity, we'll just remove known patterns
        // In a real scenario, you might want to use Redis SCAN for pattern matching
        
        // Remove some common combined data keys (last 7 days)
        for (int i = 0; i < 7; i++)
        {
            var date = DateTime.Today.AddDays(-i);
            var combinedKey = CacheKeyGenerator.GenerateCombinedDataKey(userId, date);
            await RemoveCacheAsync(combinedKey);
        }
    }
}