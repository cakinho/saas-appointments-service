using AutoFixture;
using AutoFixture.AutoMoq;
using CoreService.Application.Common.Interfaces;
using CoreService.Application.DTOs;
using CoreService.Application.Services;
using CoreService.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace CoreService.Tests.Services;

public class TimeSlotGeneratorServiceTests
{
    private readonly IFixture _fixture;
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly TimeSlotGeneratorService _service;

    public TimeSlotGeneratorServiceTests()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization());
        _mockContext = new Mock<IApplicationDbContext>();
        _service = new TimeSlotGeneratorService(_mockContext.Object);
    }

    [Fact]
    public async Task GenerateAvailableSlotsAsync_WithNoAvailabilityRule_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityRules = new List<ProfessionalAvailabilityRule>().AsQueryable();
        var mockAvailabilityRulesDbSet = CreateMockDbSet(availabilityRules);
        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockAvailabilityRulesDbSet.Object);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 60, 15);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GenerateAvailableSlotsAsync_WithBlockedDate_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = userId,
            DayOfWeek = dayOfWeek,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(17, 0),
            AvailabilityBreaks = new List<AvailabilityBreak>()
        };

        var availabilityRules = new List<ProfessionalAvailabilityRule> { availabilityRule }.AsQueryable();
        var blockedDates = new List<BlockedDate>
        {
            new() { UserId = userId, StartDate = date, EndDate = date }
        }.AsQueryable();

        var mockAvailabilityRulesDbSet = CreateMockDbSet(availabilityRules);
        var mockBlockedDatesDbSet = CreateMockDbSet(blockedDates);

        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockAvailabilityRulesDbSet.Object);
        _mockContext.Setup(x => x.BlockedDates).Returns(mockBlockedDatesDbSet.Object);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 60, 15);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GenerateAvailableSlotsAsync_WithNormalDay_ShouldReturnAvailableSlots()
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = userId,
            DayOfWeek = dayOfWeek,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(11, 0), // 2 hours window
            AvailabilityBreaks = new List<AvailabilityBreak>()
        };

        var availabilityRules = new List<ProfessionalAvailabilityRule> { availabilityRule }.AsQueryable();
        var blockedDates = new List<BlockedDate>().AsQueryable();
        var appointments = new List<Appointment>().AsQueryable();

        SetupMockDbSets(availabilityRules, blockedDates, appointments);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 60, 15); // 60min + 15min buffer

        // Assert
        result.Should().NotBeEmpty();
        result.Should().HaveCount(1); // Only one 75-minute slot fits in 2 hours
        result[0].StartTime.Should().Be("09:00");
        result[0].EndTime.Should().Be("10:15");
    }

    [Fact]
    public async Task GenerateAvailableSlotsAsync_WithBreaks_ShouldExcludeBreakTimes()
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityBreak = new AvailabilityBreak
        {
            BreakStartTime = new TimeOnly(12, 0),
            BreakEndTime = new TimeOnly(13, 0)
        };

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = userId,
            DayOfWeek = dayOfWeek,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(17, 0),
            AvailabilityBreaks = new List<AvailabilityBreak> { availabilityBreak }
        };

        var availabilityRules = new List<ProfessionalAvailabilityRule> { availabilityRule }.AsQueryable();
        var blockedDates = new List<BlockedDate>().AsQueryable();
        var appointments = new List<Appointment>().AsQueryable();

        SetupMockDbSets(availabilityRules, blockedDates, appointments);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 30, 0); // 30min service, no buffer

        // Assert
        result.Should().NotBeEmpty();
        
        // Should not have any slots that overlap with break time (12:00-13:00)
        var slotsOverlappingWithBreak = result.Where(slot =>
        {
            var startTime = TimeOnly.Parse(slot.StartTime);
            var endTime = TimeOnly.Parse(slot.EndTime);
            return (startTime < new TimeOnly(13, 0) && endTime > new TimeOnly(12, 0));
        });
        
        slotsOverlappingWithBreak.Should().BeEmpty();
    }

    [Fact]
    public async Task GenerateAvailableSlotsAsync_WithExistingAppointments_ShouldExcludeOccupiedTimes()
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = userId,
            DayOfWeek = dayOfWeek,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(17, 0),
            AvailabilityBreaks = new List<AvailabilityBreak>()
        };

        var appointment = new Appointment
        {
            User = "123", // Using string to match userId
            DateTime = new DateTimeOffset(date.AddHours(10)), // 10:00
            EndTime = new DateTimeOffset(date.AddHours(11)), // 11:00
            Status = "agendado"
        };

        var availabilityRules = new List<ProfessionalAvailabilityRule> { availabilityRule }.AsQueryable();
        var blockedDates = new List<BlockedDate>().AsQueryable();
        var appointments = new List<Appointment> { appointment }.AsQueryable();

        SetupMockDbSets(availabilityRules, blockedDates, appointments);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 30, 0); // 30min service, no buffer

        // Assert
        result.Should().NotBeEmpty();
        
        // Should not have any slots that overlap with appointment time (10:00-11:00)
        var slotsOverlappingWithAppointment = result.Where(slot =>
        {
            var startTime = TimeOnly.Parse(slot.StartTime);
            var endTime = TimeOnly.Parse(slot.EndTime);
            return (startTime < new TimeOnly(11, 0) && endTime > new TimeOnly(10, 0));
        });
        
        slotsOverlappingWithAppointment.Should().BeEmpty();
    }

    [Theory]
    [InlineData("agendado")]
    [InlineData("confirmado")]
    [InlineData("reagendado")]
    [InlineData("aguardando_resposta_humana")]
    public async Task GenerateAvailableSlotsAsync_WithBlockingAppointmentStatuses_ShouldExcludeOccupiedTimes(string status)
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = userId,
            DayOfWeek = dayOfWeek,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(17, 0),
            AvailabilityBreaks = new List<AvailabilityBreak>()
        };

        var appointment = new Appointment
        {
            User = "123",
            DateTime = new DateTimeOffset(date.AddHours(10)), // 10:00
            EndTime = new DateTimeOffset(date.AddHours(11)), // 11:00
            Status = status
        };

        var availabilityRules = new List<ProfessionalAvailabilityRule> { availabilityRule }.AsQueryable();
        var blockedDates = new List<BlockedDate>().AsQueryable();
        var appointments = new List<Appointment> { appointment }.AsQueryable();

        SetupMockDbSets(availabilityRules, blockedDates, appointments);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 30, 0);

        // Assert
        var slotsOverlappingWithAppointment = result.Where(slot =>
        {
            var startTime = TimeOnly.Parse(slot.StartTime);
            var endTime = TimeOnly.Parse(slot.EndTime);
            return (startTime < new TimeOnly(11, 0) && endTime > new TimeOnly(10, 0));
        });
        
        slotsOverlappingWithAppointment.Should().BeEmpty();
    }

    [Theory]
    [InlineData("cancelado")]
    [InlineData("não compareceu")]
    [InlineData("nao compareceu")]
    [InlineData("realizado")]
    public async Task GenerateAvailableSlotsAsync_WithNonBlockingAppointmentStatuses_ShouldNotExcludeOccupiedTimes(string status)
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = userId,
            DayOfWeek = dayOfWeek,
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(12, 0), // 2 hours window
            AvailabilityBreaks = new List<AvailabilityBreak>()
        };

        var appointment = new Appointment
        {
            User = "123",
            DateTime = new DateTimeOffset(date.AddHours(10)), // 10:00
            EndTime = new DateTimeOffset(date.AddHours(11)), // 11:00
            Status = status
        };

        var availabilityRules = new List<ProfessionalAvailabilityRule> { availabilityRule }.AsQueryable();
        var blockedDates = new List<BlockedDate>().AsQueryable();
        var appointments = new List<Appointment> { appointment }.AsQueryable();

        SetupMockDbSets(availabilityRules, blockedDates, appointments);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 30, 0);

        // Assert
        result.Should().NotBeEmpty();
        
        // Should have slots that can overlap with non-blocking appointment
        var slotsOverlappingWithAppointment = result.Where(slot =>
        {
            var startTime = TimeOnly.Parse(slot.StartTime);
            var endTime = TimeOnly.Parse(slot.EndTime);
            return (startTime < new TimeOnly(11, 0) && endTime > new TimeOnly(10, 0));
        });
        
        slotsOverlappingWithAppointment.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GenerateAvailableSlotsAsync_WithAppointmentWithoutEndTime_ShouldUseDefaultDuration()
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = userId,
            DayOfWeek = dayOfWeek,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(17, 0),
            AvailabilityBreaks = new List<AvailabilityBreak>()
        };

        var appointment = new Appointment
        {
            User = "123",
            DateTime = new DateTimeOffset(date.AddHours(10)), // 10:00
            EndTime = null, // No end time
            Status = "agendado"
        };

        var availabilityRules = new List<ProfessionalAvailabilityRule> { availabilityRule }.AsQueryable();
        var blockedDates = new List<BlockedDate>().AsQueryable();
        var appointments = new List<Appointment> { appointment }.AsQueryable();

        SetupMockDbSets(availabilityRules, blockedDates, appointments);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 15, 0);

        // Assert
        result.Should().NotBeEmpty();
        
        // Should exclude 30 minutes from 10:00 (default duration)
        var slotsOverlappingWithAppointment = result.Where(slot =>
        {
            var startTime = TimeOnly.Parse(slot.StartTime);
            var endTime = TimeOnly.Parse(slot.EndTime);
            return (startTime < new TimeOnly(10, 30) && endTime > new TimeOnly(10, 0));
        });
        
        slotsOverlappingWithAppointment.Should().BeEmpty();
    }

    [Fact]
    public async Task GenerateAvailableSlotsAsync_WithDurationAndBuffer_ShouldApplyCorrectTotalTime()
    {
        // Arrange
        var userId = "123";
        var date = new DateTime(2024, 1, 15); // Monday
        var dayOfWeek = (int)date.DayOfWeek;

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = userId,
            DayOfWeek = dayOfWeek,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30), // 1.5 hours window
            AvailabilityBreaks = new List<AvailabilityBreak>()
        };

        var availabilityRules = new List<ProfessionalAvailabilityRule> { availabilityRule }.AsQueryable();
        var blockedDates = new List<BlockedDate>().AsQueryable();
        var appointments = new List<Appointment>().AsQueryable();

        SetupMockDbSets(availabilityRules, blockedDates, appointments);

        // Act
        var result = await _service.GenerateAvailableSlotsAsync(userId, date, 60, 15); // 60min + 15min buffer = 75min total

        // Assert
        result.Should().NotBeEmpty();
        result.Should().HaveCount(1); // Only one 75-minute slot fits in 90 minutes
        result[0].StartTime.Should().Be("09:00");
        result[0].EndTime.Should().Be("10:15"); // 9:00 + 75 minutes
    }

    private void SetupMockDbSets(
        IQueryable<ProfessionalAvailabilityRule> availabilityRules,
        IQueryable<BlockedDate> blockedDates,
        IQueryable<Appointment> appointments)
    {
        var mockAvailabilityRulesDbSet = CreateMockDbSet(availabilityRules);
        var mockBlockedDatesDbSet = CreateMockDbSet(blockedDates);
        var mockAppointmentsDbSet = CreateMockDbSet(appointments);

        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockAvailabilityRulesDbSet.Object);
        _mockContext.Setup(x => x.BlockedDates).Returns(mockBlockedDatesDbSet.Object);
        _mockContext.Setup(x => x.Appointments).Returns(mockAppointmentsDbSet.Object);
    }

    private static Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
    {
        var mockSet = new Mock<DbSet<T>>();
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        
        // Setup for async operations
        mockSet.Setup(x => x.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<T, bool>>>(), It.IsAny<CancellationToken>()))
            .Returns<System.Linq.Expressions.Expression<Func<T, bool>>, CancellationToken>((predicate, ct) =>
                Task.FromResult(data.Any(predicate.Compile())));
                
        mockSet.Setup(x => x.FirstOrDefaultAsync(It.IsAny<System.Linq.Expressions.Expression<Func<T, bool>>>(), It.IsAny<CancellationToken>()))
            .Returns<System.Linq.Expressions.Expression<Func<T, bool>>, CancellationToken>((predicate, ct) =>
                Task.FromResult(data.FirstOrDefault(predicate.Compile())));

        mockSet.Setup(x => x.Include(It.IsAny<System.Linq.Expressions.Expression<Func<T, object>>>()))
            .Returns(mockSet.As<Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<T, object>>().Object);

        mockSet.Setup(x => x.ToListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(data.ToList());

        return mockSet;
    }
}