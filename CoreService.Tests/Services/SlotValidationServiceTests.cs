using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Models;
using CoreService.Application.Requests;
using CoreService.Application.Services;
using CoreService.Domain.Entities;
using Moq;
using Xunit;

namespace CoreService.Tests.Services;

public class SlotValidationServiceTests
{
    private readonly Mock<IAvailabilityValidationService> _mockValidationService;
    private readonly Mock<IAvailabilityCacheService> _mockCacheService;
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly SlotValidationService _service;

    public SlotValidationServiceTests()
    {
        _mockValidationService = new Mock<IAvailabilityValidationService>();
        _mockCacheService = new Mock<IAvailabilityCacheService>();
        _mockContext = new Mock<IApplicationDbContext>();

        _service = new SlotValidationService(
            _mockValidationService.Object,
            _mockCacheService.Object,
            _mockContext.Object);
    }

    [Fact]
    public async Task ValidateSlotAsync_WithValidSlot_ReturnsAvailable()
    {
        // Arrange
        var futureTime = DateTime.Now.AddDays(1).AddHours(10); // Tomorrow at 10:00 AM
        var request = new ValidateSlotRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            StartTime = futureTime,
            Duration = 60,
            BufferMinutos = 0
        };

        var availabilityData = new AvailabilityData
        {
            UserId = "user123",
            Date = futureTime.Date,
            AvailabilityRule = new ProfessionalAvailabilityRule
            {
                UserId = "user123",
                DayOfWeek = (int)futureTime.DayOfWeek,
                StartTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(9)), // 9:00 AM
                EndTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(17)), // 5:00 PM
                MinimumNoticeHours = 1,
                AvailabilityBreaks = new List<AvailabilityBreak>()
            },
            Services = new List<ProfessionalService>(),
            BlockedDates = new List<BlockedDate>()
        };

        // Setup mocks
        _mockValidationService.Setup(x => x.ValidateAsync(It.IsAny<CalculateAvailabilityRequest>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCacheService.Setup(x => x.GetCachedAvailabilityDataAsync("user123", futureTime.Date))
            .ReturnsAsync(availabilityData);

        // Act
        var result = await _service.ValidateSlotAsync(request);

        // Assert
        Assert.True(result.IsAvailable);
        Assert.Empty(result.Conflicts);
        Assert.Equal(request.StartTime, result.StartTime);
        Assert.Equal(request.StartTime.AddMinutes(request.Duration), result.EndTime);
    }

    [Fact]
    public async Task ValidateSlotAsync_WithNoAvailabilityRule_ReturnsUnavailable()
    {
        // Arrange
        var request = new ValidateSlotRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            StartTime = DateTime.Today.AddHours(10),
            Duration = 60
        };

        var availabilityData = new AvailabilityData
        {
            UserId = "user123",
            Date = DateTime.Today,
            AvailabilityRule = null, // No availability rule
            Services = new List<ProfessionalService>(),
            BlockedDates = new List<BlockedDate>()
        };

        // Setup mocks
        _mockValidationService.Setup(x => x.ValidateAsync(It.IsAny<CalculateAvailabilityRequest>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCacheService.Setup(x => x.GetCachedAvailabilityDataAsync("user123", DateTime.Today))
            .ReturnsAsync(availabilityData);

        // Act
        var result = await _service.ValidateSlotAsync(request);

        // Assert
        Assert.False(result.IsAvailable);
        Assert.Contains("Profissional não possui regras de disponibilidade configuradas para este dia da semana", result.Conflicts);
    }

    [Fact]
    public async Task ValidateSlotAsync_WithBlockedDate_ReturnsUnavailable()
    {
        // Arrange
        var request = new ValidateSlotRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            StartTime = DateTime.Today.AddHours(10),
            Duration = 60
        };

        var availabilityData = new AvailabilityData
        {
            UserId = "user123",
            Date = DateTime.Today,
            AvailabilityRule = new ProfessionalAvailabilityRule
            {
                UserId = "user123",
                DayOfWeek = (int)DateTime.Today.DayOfWeek,
                StartTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(9)),
                EndTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(17)),
                MinimumNoticeHours = 1,
                AvailabilityBreaks = new List<AvailabilityBreak>()
            },
            Services = new List<ProfessionalService>(),
            BlockedDates = new List<BlockedDate>
            {
                new BlockedDate
                {
                    UserId = "user123",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today,
                    Reason = "Férias"
                }
            }
        };

        // Setup mocks
        _mockValidationService.Setup(x => x.ValidateAsync(It.IsAny<CalculateAvailabilityRequest>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCacheService.Setup(x => x.GetCachedAvailabilityDataAsync("user123", DateTime.Today))
            .ReturnsAsync(availabilityData);

        // Act
        var result = await _service.ValidateSlotAsync(request);

        // Assert
        Assert.False(result.IsAvailable);
        Assert.Contains("Data bloqueada - Férias", result.Conflicts);
    }
}