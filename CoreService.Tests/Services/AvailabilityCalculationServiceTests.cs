using AutoFixture;
using AutoFixture.AutoMoq;
using CoreService.Application.DTOs;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using CoreService.Application.Services;
using FluentAssertions;
using Moq;

namespace CoreService.Tests.Services;

public class AvailabilityCalculationServiceTests
{
    private readonly IFixture _fixture;
    private readonly Mock<IAvailabilityValidationService> _mockValidationService;
    private readonly Mock<ITimeSlotGeneratorService> _mockTimeSlotGeneratorService;
    private readonly AvailabilityCalculationService _service;

    public AvailabilityCalculationServiceTests()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization());
        _mockValidationService = new Mock<IAvailabilityValidationService>();
        _mockTimeSlotGeneratorService = new Mock<ITimeSlotGeneratorService>();
        _service = new AvailabilityCalculationService(
            _mockValidationService.Object,
            _mockTimeSlotGeneratorService.Object);
    }

    [Fact]
    public async Task CalculateAvailabilityAsync_ValidRequest_ReturnsAvailableSlots()
    {
        // Arrange
        var request = new CalculateAvailabilityRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            Duration = 60,
            BufferMinutos = 15,
            Date = DateTime.Today.AddDays(1)
        };

        var expectedSlots = new List<TimeSlot>
        {
            new TimeSlot { StartTime = "09:00", EndTime = "10:15" },
            new TimeSlot { StartTime = "10:30", EndTime = "11:45" }
        };

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockTimeSlotGeneratorService
            .Setup(x => x.GenerateAvailableSlotsAsync(
                request.UserId,
                request.Date.Date,
                request.Duration,
                request.BufferMinutos,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedSlots);

        // Act
        var result = await _service.CalculateAvailabilityAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.AvailableSlots.Should().HaveCount(2);
        result.AvailableSlots[0].StartTime.Should().Be("09:00");
        result.AvailableSlots[0].EndTime.Should().Be("10:15");
        result.AvailableSlots[1].StartTime.Should().Be("10:30");
        result.AvailableSlots[1].EndTime.Should().Be("11:45");
    }

    [Fact]
    public async Task CalculateAvailabilityAsync_NoAvailableSlots_ReturnsEmptyList()
    {
        // Arrange
        var request = new CalculateAvailabilityRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            Duration = 60,
            BufferMinutos = 15,
            Date = DateTime.Today.AddDays(1)
        };

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockTimeSlotGeneratorService
            .Setup(x => x.GenerateAvailableSlotsAsync(
                request.UserId,
                request.Date.Date,
                request.Duration,
                request.BufferMinutos,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TimeSlot>());

        // Act
        var result = await _service.CalculateAvailabilityAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.AvailableSlots.Should().BeEmpty();
    }

    [Fact]
    public async Task CalculateAvailabilityAsync_ValidationFails_ThrowsException()
    {
        // Arrange
        var request = new CalculateAvailabilityRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            Duration = 60,
            BufferMinutos = 15,
            Date = DateTime.Today.AddDays(1)
        };

        var validationException = new ArgumentException("Invalid request");

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(validationException);

        // Act & Assert
        await _service.Invoking(s => s.CalculateAvailabilityAsync(request))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage("Invalid request");
        
        // Verify that time slot generator was not called
        _mockTimeSlotGeneratorService.Verify(
            x => x.GenerateAvailableSlotsAsync(
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<int>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CalculateAvailabilityAsync_DateWithTime_NormalizesToDateOnly()
    {
        // Arrange
        var dateWithTime = new DateTime(2024, 12, 15, 14, 30, 45); // 2:30:45 PM
        var request = new CalculateAvailabilityRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            Duration = 60,
            BufferMinutos = 15,
            Date = dateWithTime
        };

        var expectedSlots = new List<TimeSlot>
        {
            new TimeSlot { StartTime = "09:00", EndTime = "10:15" }
        };

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockTimeSlotGeneratorService
            .Setup(x => x.GenerateAvailableSlotsAsync(
                request.UserId,
                dateWithTime.Date, // Should be normalized to date only
                request.Duration,
                request.BufferMinutos,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedSlots);

        // Act
        var result = await _service.CalculateAvailabilityAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.AvailableSlots.Should().HaveCount(1);
        
        // Verify that the date was normalized (time component removed)
        _mockTimeSlotGeneratorService.Verify(
            x => x.GenerateAvailableSlotsAsync(
                request.UserId,
                dateWithTime.Date,
                request.Duration,
                request.BufferMinutos,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CalculateAvailabilityAsync_CallsServicesInCorrectOrder()
    {
        // Arrange
        var request = new CalculateAvailabilityRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            Duration = 60,
            BufferMinutos = 15,
            Date = DateTime.Today.AddDays(1)
        };

        var callOrder = new List<string>();

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("Validation"))
            .Returns(Task.CompletedTask);

        _mockTimeSlotGeneratorService
            .Setup(x => x.GenerateAvailableSlotsAsync(
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<int>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("TimeSlotGeneration"))
            .ReturnsAsync(new List<TimeSlot>());

        // Act
        await _service.CalculateAvailabilityAsync(request);

        // Assert
        callOrder.Should().HaveCount(2);
        callOrder[0].Should().Be("Validation");
        callOrder[1].Should().Be("TimeSlotGeneration");
    }

    [Fact]
    public async Task CalculateAvailabilityAsync_PassesCorrectParametersToTimeSlotGenerator()
    {
        // Arrange
        var request = new CalculateAvailabilityRequest
        {
            UserId = "user789",
            ServiceId = "service123",
            Duration = 45,
            BufferMinutos = 10,
            Date = new DateTime(2024, 12, 20, 8, 0, 0)
        };

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockTimeSlotGeneratorService
            .Setup(x => x.GenerateAvailableSlotsAsync(
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<int>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TimeSlot>());

        // Act
        await _service.CalculateAvailabilityAsync(request);

        // Assert
        _mockTimeSlotGeneratorService.Verify(
            x => x.GenerateAvailableSlotsAsync(
                "user789",
                new DateTime(2024, 12, 20), // Date normalized
                45,
                10,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CalculateAvailabilityAsync_CancellationTokenPropagated()
    {
        // Arrange
        var request = new CalculateAvailabilityRequest
        {
            UserId = "user123",
            ServiceId = "service456",
            Duration = 60,
            BufferMinutos = 15,
            Date = DateTime.Today.AddDays(1)
        };

        var cancellationToken = new CancellationToken();

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, cancellationToken))
            .Returns(Task.CompletedTask);

        _mockTimeSlotGeneratorService
            .Setup(x => x.GenerateAvailableSlotsAsync(
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<int>(),
                It.IsAny<int?>(),
                cancellationToken))
            .ReturnsAsync(new List<TimeSlot>());

        // Act
        await _service.CalculateAvailabilityAsync(request, cancellationToken);

        // Assert
        _mockValidationService.Verify(
            x => x.ValidateAsync(request, cancellationToken),
            Times.Once);

        _mockTimeSlotGeneratorService.Verify(
            x => x.GenerateAvailableSlotsAsync(
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<int>(),
                It.IsAny<int?>(),
                cancellationToken),
            Times.Once);
    }
}