using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CoreService.Application.Common.Utilities;

/// <summary>
/// Utility class for generating standardized cache keys for availability data
/// </summary>
public static class CacheKeyGenerator
{
    private const string KeyPrefix = "availability";
    private const string KeySeparator = ":";
    
    // Key patterns
    private const string RulesPattern = "rules";
    private const string ServicesPattern = "services";
    private const string BlockedPattern = "blocked";
    private const string DataPattern = "data";
    
    // Validation regex patterns
    private static readonly Regex UserIdValidationRegex = new(@"^[a-zA-Z0-9_-]+$", RegexOptions.Compiled);
    private static readonly Regex DateFormatRegex = new(@"^\d{4}-\d{2}-\d{2}$", RegexOptions.Compiled);

    /// <summary>
    /// Generates cache key for professional availability rules
    /// Format: "availability:rules:{userId}:{dayOfWeek}"
    /// </summary>
    /// <param name="userId">The professional user ID</param>
    /// <param name="dayOfWeek">Day of week (0-6, where 0 = Sunday)</param>
    /// <returns>Formatted cache key</returns>
    public static string GenerateRulesKey(string userId, int dayOfWeek)
    {
        ValidateUserId(userId);
        ValidateDayOfWeek(dayOfWeek);
        
        return $"{KeyPrefix}{KeySeparator}{RulesPattern}{KeySeparator}{SanitizeUserId(userId)}{KeySeparator}{dayOfWeek}";
    }

    /// <summary>
    /// Generates cache key for professional services
    /// Format: "availability:services:{userId}"
    /// </summary>
    /// <param name="userId">The professional user ID</param>
    /// <returns>Formatted cache key</returns>
    public static string GenerateServicesKey(string userId)
    {
        ValidateUserId(userId);
        
        return $"{KeyPrefix}{KeySeparator}{ServicesPattern}{KeySeparator}{SanitizeUserId(userId)}";
    }

    /// <summary>
    /// Generates cache key for blocked dates
    /// Format: "availability:blocked:{userId}:{date:yyyy-MM-dd}"
    /// </summary>
    /// <param name="userId">The professional user ID</param>
    /// <param name="date">The blocked date</param>
    /// <returns>Formatted cache key</returns>
    public static string GenerateBlockedDatesKey(string userId, DateTime date)
    {
        ValidateUserId(userId);
        
        var dateString = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return $"{KeyPrefix}{KeySeparator}{BlockedPattern}{KeySeparator}{SanitizeUserId(userId)}{KeySeparator}{dateString}";
    }

    /// <summary>
    /// Generates cache key for combined availability data
    /// Format: "availability:data:{userId}:{date:yyyy-MM-dd}"
    /// </summary>
    /// <param name="userId">The professional user ID</param>
    /// <param name="date">The availability date</param>
    /// <returns>Formatted cache key</returns>
    public static string GenerateCombinedDataKey(string userId, DateTime date)
    {
        ValidateUserId(userId);
        
        var dateString = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return $"{KeyPrefix}{KeySeparator}{DataPattern}{KeySeparator}{SanitizeUserId(userId)}{KeySeparator}{dateString}";
    }

    /// <summary>
    /// Generates pattern for invalidating all rules for a user
    /// Format: "availability:rules:{userId}:*"
    /// </summary>
    /// <param name="userId">The professional user ID</param>
    /// <returns>Pattern for cache invalidation</returns>
    public static string GenerateRulesPattern(string userId)
    {
        ValidateUserId(userId);
        
        return $"{KeyPrefix}{KeySeparator}{RulesPattern}{KeySeparator}{SanitizeUserId(userId)}{KeySeparator}*";
    }

    /// <summary>
    /// Generates pattern for invalidating all blocked dates for a user
    /// Format: "availability:blocked:{userId}:*"
    /// </summary>
    /// <param name="userId">The professional user ID</param>
    /// <returns>Pattern for cache invalidation</returns>
    public static string GenerateBlockedDatesPattern(string userId)
    {
        ValidateUserId(userId);
        
        return $"{KeyPrefix}{KeySeparator}{BlockedPattern}{KeySeparator}{SanitizeUserId(userId)}{KeySeparator}*";
    }

    /// <summary>
    /// Generates pattern for invalidating all data for a user
    /// Format: "availability:data:{userId}:*"
    /// </summary>
    /// <param name="userId">The professional user ID</param>
    /// <returns>Pattern for cache invalidation</returns>
    public static string GenerateDataPattern(string userId)
    {
        ValidateUserId(userId);
        
        return $"{KeyPrefix}{KeySeparator}{DataPattern}{KeySeparator}{SanitizeUserId(userId)}{KeySeparator}*";
    }

    /// <summary>
    /// Generates pattern for invalidating all cache entries for a user
    /// Format: "availability:*:{userId}:*"
    /// </summary>
    /// <param name="userId">The professional user ID</param>
    /// <returns>Pattern for cache invalidation</returns>
    public static string GenerateAllUserDataPattern(string userId)
    {
        ValidateUserId(userId);
        
        return $"{KeyPrefix}{KeySeparator}*{KeySeparator}{SanitizeUserId(userId)}{KeySeparator}*";
    }

    /// <summary>
    /// Validates if a cache key follows the expected format
    /// </summary>
    /// <param name="key">The cache key to validate</param>
    /// <returns>True if the key is valid, false otherwise</returns>
    public static bool IsValidCacheKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return false;

        if (!key.StartsWith(KeyPrefix + KeySeparator))
            return false;

        var parts = key.Split(KeySeparator);
        if (parts.Length < 3)
            return false;

        // Check if the pattern is one of the expected ones
        var pattern = parts[1];
        return pattern is RulesPattern or ServicesPattern or BlockedPattern or DataPattern;
    }

    /// <summary>
    /// Extracts the user ID from a cache key
    /// </summary>
    /// <param name="key">The cache key</param>
    /// <returns>The user ID if found, null otherwise</returns>
    public static string? ExtractUserIdFromKey(string key)
    {
        if (!IsValidCacheKey(key))
            return null;

        var parts = key.Split(KeySeparator);
        if (parts.Length < 3)
            return null;

        return parts[2]; // User ID is always the third part
    }

    /// <summary>
    /// Validates user ID format and throws exception if invalid
    /// </summary>
    /// <param name="userId">The user ID to validate</param>
    /// <exception cref="ArgumentException">Thrown when user ID is invalid</exception>
    private static void ValidateUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID cannot be null or empty", nameof(userId));

        if (!UserIdValidationRegex.IsMatch(userId))
            throw new ArgumentException("User ID contains invalid characters. Only alphanumeric characters, hyphens, and underscores are allowed.", nameof(userId));

        if (userId.Length > 50)
            throw new ArgumentException("User ID cannot exceed 50 characters", nameof(userId));
    }

    /// <summary>
    /// Validates day of week value
    /// </summary>
    /// <param name="dayOfWeek">Day of week value to validate</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when day of week is invalid</exception>
    private static void ValidateDayOfWeek(int dayOfWeek)
    {
        if (dayOfWeek < 0 || dayOfWeek > 6)
            throw new ArgumentOutOfRangeException(nameof(dayOfWeek), "Day of week must be between 0 (Sunday) and 6 (Saturday)");
    }

    /// <summary>
    /// Sanitizes user ID by removing potentially problematic characters
    /// </summary>
    /// <param name="userId">The user ID to sanitize</param>
    /// <returns>Sanitized user ID</returns>
    private static string SanitizeUserId(string userId)
    {
        // Remove any characters that could cause issues in Redis keys
        return userId.Replace(" ", "_").Replace(":", "_").Replace("*", "_").Replace("?", "_");
    }
}