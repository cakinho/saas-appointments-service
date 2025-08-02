using System;
using CoreService.Application.Common.Utilities;
using Xunit;

namespace CoreService.Tests.Common;

public class CacheKeyGeneratorTests
{
    private const string ValidUserId = "user123";
    private const string ValidUserIdWithSpecialChars = "user-123_test";
    private readonly DateTime TestDate = new(2025, 2, 1);

    [Fact]
    public void GenerateRulesKey_WithValidInputs_ReturnsCorrectFormat()
    {
        // Arrange
        const int dayOfWeek = 1; // Monday

        // Act
        var result = CacheKeyGenerator.GenerateRulesKey(ValidUserId, dayOfWeek);

        // Assert
        Assert.Equal("availability:rules:user123:1", result);
    }

    [Theory]
    [InlineData(0)] // Sunday
    [InlineData(1)] // Monday
    [InlineData(6)] // Saturday
    public void GenerateRulesKey_WithValidDayOfWeek_ReturnsCorrectKey(int dayOfWeek)
    {
        // Act
        var result = CacheKeyGenerator.GenerateRulesKey(ValidUserId, dayOfWeek);

        // Assert
        Assert.Equal($"availability:rules:user123:{dayOfWeek}", result);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(7)]
    [InlineData(10)]
    public void GenerateRulesKey_WithInvalidDayOfWeek_ThrowsArgumentOutOfRangeException(int invalidDayOfWeek)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => 
            CacheKeyGenerator.GenerateRulesKey(ValidUserId, invalidDayOfWeek));
    }

    [Fact]
    public void GenerateServicesKey_WithValidUserId_ReturnsCorrectFormat()
    {
        // Act
        var result = CacheKeyGenerator.GenerateServicesKey(ValidUserId);

        // Assert
        Assert.Equal("availability:services:user123", result);
    }

    [Fact]
    public void GenerateBlockedDatesKey_WithValidInputs_ReturnsCorrectFormat()
    {
        // Act
        var result = CacheKeyGenerator.GenerateBlockedDatesKey(ValidUserId, TestDate);

        // Assert
        Assert.Equal("availability:blocked:user123:2025-02-01", result);
    }

    [Fact]
    public void GenerateCombinedDataKey_WithValidInputs_ReturnsCorrectFormat()
    {
        // Act
        var result = CacheKeyGenerator.GenerateCombinedDataKey(ValidUserId, TestDate);

        // Assert
        Assert.Equal("availability:data:user123:2025-02-01", result);
    }

    [Fact]
    public void GenerateRulesPattern_WithValidUserId_ReturnsCorrectPattern()
    {
        // Act
        var result = CacheKeyGenerator.GenerateRulesPattern(ValidUserId);

        // Assert
        Assert.Equal("availability:rules:user123:*", result);
    }

    [Fact]
    public void GenerateBlockedDatesPattern_WithValidUserId_ReturnsCorrectPattern()
    {
        // Act
        var result = CacheKeyGenerator.GenerateBlockedDatesPattern(ValidUserId);

        // Assert
        Assert.Equal("availability:blocked:user123:*", result);
    }

    [Fact]
    public void GenerateDataPattern_WithValidUserId_ReturnsCorrectPattern()
    {
        // Act
        var result = CacheKeyGenerator.GenerateDataPattern(ValidUserId);

        // Assert
        Assert.Equal("availability:data:user123:*", result);
    }

    [Fact]
    public void GenerateAllUserDataPattern_WithValidUserId_ReturnsCorrectPattern()
    {
        // Act
        var result = CacheKeyGenerator.GenerateAllUserDataPattern(ValidUserId);

        // Assert
        Assert.Equal("availability:*:user123:*", result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GenerateRulesKey_WithInvalidUserId_ThrowsArgumentException(string invalidUserId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
            CacheKeyGenerator.GenerateRulesKey(invalidUserId, 1));
    }

    [Theory]
    [InlineData("user@123")] // Contains @
    [InlineData("user 123")] // Contains space (will be sanitized but validation should catch it)
    [InlineData("user:123")] // Contains colon
    [InlineData("user*123")] // Contains asterisk
    public void GenerateRulesKey_WithInvalidCharacters_ThrowsArgumentException(string invalidUserId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
            CacheKeyGenerator.GenerateRulesKey(invalidUserId, 1));
    }

    [Fact]
    public void GenerateRulesKey_WithTooLongUserId_ThrowsArgumentException()
    {
        // Arrange
        var longUserId = new string('a', 51); // 51 characters

        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
            CacheKeyGenerator.GenerateRulesKey(longUserId, 1));
    }

    [Fact]
    public void GenerateRulesKey_WithSpecialCharactersInUserId_SanitizesCorrectly()
    {
        // Act
        var result = CacheKeyGenerator.GenerateRulesKey(ValidUserIdWithSpecialChars, 1);

        // Assert
        Assert.Equal("availability:rules:user-123_test:1", result);
    }

    [Theory]
    [InlineData("availability:rules:user123:1", true)]
    [InlineData("availability:services:user123", true)]
    [InlineData("availability:blocked:user123:2025-02-01", true)]
    [InlineData("availability:data:user123:2025-02-01", true)]
    [InlineData("invalid:rules:user123:1", false)]
    [InlineData("availability:invalid:user123:1", false)]
    [InlineData("availability", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidCacheKey_WithVariousKeys_ReturnsExpectedResult(string key, bool expected)
    {
        // Act
        var result = CacheKeyGenerator.IsValidCacheKey(key);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("availability:rules:user123:1", "user123")]
    [InlineData("availability:services:user456", "user456")]
    [InlineData("availability:blocked:user789:2025-02-01", "user789")]
    [InlineData("availability:data:user-test_123:2025-02-01", "user-test_123")]
    public void ExtractUserIdFromKey_WithValidKeys_ReturnsCorrectUserId(string key, string expectedUserId)
    {
        // Act
        var result = CacheKeyGenerator.ExtractUserIdFromKey(key);

        // Assert
        Assert.Equal(expectedUserId, result);
    }

    [Theory]
    [InlineData("invalid:key")]
    [InlineData("availability")]
    [InlineData("")]
    [InlineData(null)]
    public void ExtractUserIdFromKey_WithInvalidKeys_ReturnsNull(string invalidKey)
    {
        // Act
        var result = CacheKeyGenerator.ExtractUserIdFromKey(invalidKey);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GenerateBlockedDatesKey_WithDifferentDates_ReturnsCorrectDateFormat()
    {
        // Arrange
        var dates = new[]
        {
            new DateTime(2025, 1, 1),
            new DateTime(2025, 12, 31),
            new DateTime(2025, 6, 15)
        };

        var expectedFormats = new[]
        {
            "availability:blocked:user123:2025-01-01",
            "availability:blocked:user123:2025-12-31",
            "availability:blocked:user123:2025-06-15"
        };

        // Act & Assert
        for (int i = 0; i < dates.Length; i++)
        {
            var result = CacheKeyGenerator.GenerateBlockedDatesKey(ValidUserId, dates[i]);
            Assert.Equal(expectedFormats[i], result);
        }
    }

    [Fact]
    public void GenerateCombinedDataKey_WithDifferentDates_ReturnsCorrectDateFormat()
    {
        // Arrange
        var dates = new[]
        {
            new DateTime(2025, 1, 1),
            new DateTime(2025, 12, 31),
            new DateTime(2025, 6, 15)
        };

        var expectedFormats = new[]
        {
            "availability:data:user123:2025-01-01",
            "availability:data:user123:2025-12-31",
            "availability:data:user123:2025-06-15"
        };

        // Act & Assert
        for (int i = 0; i < dates.Length; i++)
        {
            var result = CacheKeyGenerator.GenerateCombinedDataKey(ValidUserId, dates[i]);
            Assert.Equal(expectedFormats[i], result);
        }
    }

    [Fact]
    public void AllMethods_WithSameUserId_ProduceDifferentKeys()
    {
        // Arrange
        var keys = new[]
        {
            CacheKeyGenerator.GenerateRulesKey(ValidUserId, 1),
            CacheKeyGenerator.GenerateServicesKey(ValidUserId),
            CacheKeyGenerator.GenerateBlockedDatesKey(ValidUserId, TestDate),
            CacheKeyGenerator.GenerateCombinedDataKey(ValidUserId, TestDate)
        };

        // Act & Assert
        for (int i = 0; i < keys.Length; i++)
        {
            for (int j = i + 1; j < keys.Length; j++)
            {
                Assert.NotEqual(keys[i], keys[j]);
            }
        }
    }

    [Fact]
    public void AllPatternMethods_WithSameUserId_ProduceDifferentPatterns()
    {
        // Arrange
        var patterns = new[]
        {
            CacheKeyGenerator.GenerateRulesPattern(ValidUserId),
            CacheKeyGenerator.GenerateBlockedDatesPattern(ValidUserId),
            CacheKeyGenerator.GenerateDataPattern(ValidUserId),
            CacheKeyGenerator.GenerateAllUserDataPattern(ValidUserId)
        };

        // Act & Assert
        for (int i = 0; i < patterns.Length; i++)
        {
            for (int j = i + 1; j < patterns.Length; j++)
            {
                Assert.NotEqual(patterns[i], patterns[j]);
            }
        }
    }
}