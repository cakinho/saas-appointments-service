using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;
using CoreService.Application.Services;
using CoreService.Application.Common.Interfaces;
using CoreService.Application.Models;
using CoreService.Domain.Entities;

namespace CoreService.Tests.Services;

public class AvailabilityCacheServiceTests
{
    private readonly Mock<IDistributedCache> _mockDistributedCache;
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<ILogger<AvailabilityCacheService>> _mockLogger;
    private readonly AvailabilityCacheService _cacheService;

    public AvailabilityCacheServiceTests()
    {
        _mockDistributedCache = new Mock<IDistributedCache>();
        _mockContext = new Mock<IApplicationDbContext>();
        _mockLogger = new Mock<ILogger<AvailabilityCacheService>>();
        
        _cacheService = new AvailabilityCacheService(
            _mockDistributedCache.Object,
            _mockContext.Object,
            _mockLogger.Object);
    }

    #region Cache Hit Tests

    [Fact]
    public async Task GetAvailabilityRulesAsync_CacheHit_ReturnsDataFromCache()
    {
        // Arrange
        const string userId = "user123";
        const int dayOfWeek = 1;
        var expectedRule = new ProfessionalAvailabilityRule
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            DayOfWeek = dayOfWeek
        };

        var serializedData = JsonSerializer.Serialize(expectedRule);
        _mockDistributedCache.Setup(x => x.GetStringAsync(It.IsAny<string>(), default))
            .ReturnsAsync(serializedData);

        // Act
        var result = await _cacheService.GetAvailabilityRulesAsync(userId, dayOfWeek);

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(userId);
        result.DayOfWeek.Should().Be(dayOfWeek);
    }

    [Fact]
    public async Task GetProfessionalServicesAsync_CacheHit_ReturnsDataFromCache()
    {
        // Arrange
        const string userId = "user123";
        var expectedServices = new List<ProfessionalService>
        {
            new() { Id = Guid.NewGuid().ToString(), UserId = userId, ServiceId = "service1" }
        };

        var serializedData = JsonSerializer.Serialize(expectedServices);
        _mockDistributedCache.Setup(x => x.GetStringAsync(It.IsAny<string>(), default))
            .ReturnsAsync(serializedData);

        // Act
        var result = await _cacheService.GetProfessionalServicesAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.First().UserId.Should().Be(userId);
    }

    [Fact]
    public async Task GetBlockedDatesAsync_CacheHit_ReturnsDataFromCache()
    {
        // Arrange
        const string userId = "user123";
        var date = new DateTime(2025, 2, 1);
        var expectedBlockedDates = new List<BlockedDate>
        {
            new() { Id = Guid.NewGuid().ToString(), UserId = userId, StartDate = date, EndDate = date }
        };

        var serializedData = JsonSerializer.Serialize(expectedBlockedDates);
        _mockDistributedCache.Setup(x => x.GetStringAsync(It.IsAny<string>(), default))
            .ReturnsAsync(serializedData);

        // Act
        var result = await _cacheService.GetBlockedDatesAsync(userId, date);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.First().UserId.Should().Be(userId);
    }

    #endregion

    #region Cache Miss / Fallback Tests

    [Fact]
    public async Task GetAvailabilityRulesAsync_CacheMiss_FallsBackToDatabase()
    {
        // Arrange
        const string userId = "user123";
        const int dayOfWeek = 1;
        var expectedRule = new ProfessionalAvailabilityRule
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            DayOfWeek = dayOfWeek
        };

        _mockDistributedCache.Setup(x => x.GetStringAsync(It.IsAny<string>(), default))
            .ReturnsAsync((string?)null);

        var mockDbSet = new Mock<DbSet<ProfessionalAvailabilityRule>>();
        mockDbSet.Setup(x => x.FirstOrDefaultAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProfessionalAvailabilityRule, bool>>>(), default))
            .ReturnsAsync(expectedRule);
        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockDbSet.Object);

        // Act
        var result = await _cacheService.GetAvailabilityRulesAsync(userId, dayOfWeek);

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(userId);
        mockDbSet.Verify(x => x.FirstOrDefaultAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProfessionalAvailabilityRule, bool>>>(), default), Times.Once);
    }

    [Fact]
    public async Task GetProfessionalServicesAsync_CacheMiss_FallsBackToDatabase()
    {
        // Arrange
        const string userId = "user123";
        var expectedServices = new List<ProfessionalService>
        {
            new() { Id = Guid.NewGuid().ToString(), UserId = userId, ServiceId = "service1" }
        };

        _mockDistributedCache.Setup(x => x.GetStringAsync(It.IsAny<string>(), default))
            .ReturnsAsync((string?)null);

        var mockDbSet = new Mock<DbSet<ProfessionalService>>();
        mockDbSet.Setup(x => x.Where(It.IsAny<System.Linq.Expressions.Expression<Func<ProfessionalService, bool>>>()))
            .Returns(expectedServices.AsQueryable());
        _mockContext.Setup(x => x.ProfessionalServices).Returns(mockDbSet.Object);

        // Act
        var result = await _cacheService.GetProfessionalServicesAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.First().UserId.Should().Be(userId);
    }

    [Fact]
    public async Task GetCachedAvailabilityDataAsync_CacheMiss_FallsBackToDatabase()
    {
        // Arrange
        const string userId = "user123";
        var date = new DateTime(2025, 2, 1);

        _mockDistributedCache.Setup(x => x.GetStringAsync(It.IsAny<string>(), default))
            .ReturnsAsync((string?)null);

        var mockRulesDbSet = new Mock<DbSet<ProfessionalAvailabilityRule>>();
        mockRulesDbSet.Setup(x => x.FirstOrDefaultAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProfessionalAvailabilityRule, bool>>>(), default))
            .ReturnsAsync((ProfessionalAvailabilityRule?)null);

        var mockServicesDbSet = new Mock<DbSet<ProfessionalService>>();
        mockServicesDbSet.Setup(x => x.Where(It.IsAny<System.Linq.Expressions.Expression<Func<ProfessionalService, bool>>>()))
            .Returns(new List<ProfessionalService>().AsQueryable());

        var mockBlockedDbSet = new Mock<DbSet<BlockedDate>>();
        mockBlockedDbSet.Setup(x => x.Where(It.IsAny<System.Linq.Expressions.Expression<Func<BlockedDate, bool>>>()))
            .Returns(new List<BlockedDate>().AsQueryable());

        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockRulesDbSet.Object);
        _mockContext.Setup(x => x.ProfessionalServices).Returns(mockServicesDbSet.Object);
        _mockContext.Setup(x => x.BlockedDates).Returns(mockBlockedDbSet.Object);

        // Act
        var result = await _cacheService.GetCachedAvailabilityDataAsync(userId, date);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(userId);
        result.Date.Should().Be(date);
    }

    #endregion

    #region Cache Invalidation Tests

    [Fact]
    public async Task InvalidateAvailabilityRulesAsync_CallsRemoveCacheForAllDays()
    {
        // Arrange
        const string userId = "user123";
        
        // Act
        await _cacheService.InvalidateAvailabilityRulesAsync(userId);

        // Assert
        _mockDistributedCache.Verify(
            x => x.RemoveAsync(It.IsAny<string>(), default),
            Times.AtLeast(7)); // 7 days of the week
    }

    [Fact]
    public async Task InvalidateProfessionalServicesAsync_CallsRemoveCache()
    {
        // Arrange
        const string userId = "user123";
        
        // Act
        await _cacheService.InvalidateProfessionalServicesAsync(userId);

        // Assert
        _mockDistributedCache.Verify(
            x => x.RemoveAsync(It.IsAny<string>(), default),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task InvalidateBlockedDatesAsync_CallsRemoveCache()
    {
        // Arrange
        const string userId = "user123";
        var date = new DateTime(2025, 2, 1);
        
        // Act
        await _cacheService.InvalidateBlockedDatesAsync(userId, date);

        // Assert
        _mockDistributedCache.Verify(
            x => x.RemoveAsync(It.IsAny<string>(), default),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task InvalidateAllUserDataAsync_CallsMultipleRemoveOperations()
    {
        // Arrange
        const string userId = "user123";
        
        // Act
        await _cacheService.InvalidateAllUserDataAsync(userId);

        // Assert
        _mockDistributedCache.Verify(
            x => x.RemoveAsync(It.IsAny<string>(), default),
            Times.AtLeast(8)); // Rules + services + patterns
    }

    #endregion

    #region Health Check Tests

    [Fact]
    public async Task GetHealthStatusAsync_WithWorkingCache_ReturnsHealthyStatus()
    {
        // Arrange
        _mockDistributedCache.Setup(x => x.SetStringAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DistributedCacheEntryOptions>(), default))
            .Returns(Task.CompletedTask);
        _mockDistributedCache.Setup(x => x.GetStringAsync(It.IsAny<string>(), default))
            .ReturnsAsync("ping");
        _mockDistributedCache.Setup(x => x.RemoveAsync(It.IsAny<string>(), default))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _cacheService.GetHealthStatusAsync();

        // Assert
        result.IsHealthy.Should().BeTrue();
        result.Status.Should().Be("Healthy");
    }

    [Fact]
    public async Task GetHealthStatusAsync_WithException_ReturnsUnhealthyStatus()
    {
        // Arrange
        _mockDistributedCache.Setup(x => x.SetStringAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DistributedCacheEntryOptions>(), default))
            .ThrowsAsync(new Exception("Connection failed"));

        // Act
        var result = await _cacheService.GetHealthStatusAsync();

        // Assert
        result.IsHealthy.Should().BeFalse();
        result.Status.Should().Be("Unhealthy");
        result.ErrorMessage.Should().NotBeNullOrEmpty();
    }

    #endregion

    #region Metrics Tests

    [Fact]
    public void GetMetrics_ReturnsValidMetricsObject()
    {
        // Act
        var metrics = _cacheService.GetMetrics();

        // Assert
        metrics.Should().NotBeNull();
        metrics.TotalHits.Should().BeGreaterOrEqualTo(0);
        metrics.TotalMisses.Should().BeGreaterOrEqualTo(0);
    }

    [Fact]
    public void CacheMetrics_RecordHit_IncrementsCounters()
    {
        // Arrange
        var metrics = new CacheMetrics();

        // Act
        metrics.RecordHit("TestType");

        // Assert
        metrics.TotalHits.Should().Be(1);
        metrics.TotalMisses.Should().Be(0);
        metrics.HitRate.Should().Be(1.0);
    }

    [Fact]
    public void CacheMetrics_RecordMiss_IncrementsCounters()
    {
        // Arrange
        var metrics = new CacheMetrics();

        // Act
        metrics.RecordMiss("TestType");

        // Assert
        metrics.TotalHits.Should().Be(0);
        metrics.TotalMisses.Should().Be(1);
        metrics.HitRate.Should().Be(0.0);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public async Task GetAvailabilityRulesAsync_CacheException_FallsBackToDatabase()
    {
        // Arrange
        const string userId = "user123";
        const int dayOfWeek = 1;
        var expectedRule = new ProfessionalAvailabilityRule
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            DayOfWeek = dayOfWeek
        };

        _mockDistributedCache.Setup(x => x.GetStringAsync(It.IsAny<string>(), default))
            .ThrowsAsync(new Exception("Redis connection failed"));

        var mockDbSet = new Mock<DbSet<ProfessionalAvailabilityRule>>();
        mockDbSet.Setup(x => x.FirstOrDefaultAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProfessionalAvailabilityRule, bool>>>(), default))
            .ReturnsAsync(expectedRule);
        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockDbSet.Object);

        // Act
        var result = await _cacheService.GetAvailabilityRulesAsync(userId, dayOfWeek);

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(userId);
        mockDbSet.Verify(x => x.FirstOrDefaultAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ProfessionalAvailabilityRule, bool>>>(), default), Times.Once);
    }

    #endregion
}