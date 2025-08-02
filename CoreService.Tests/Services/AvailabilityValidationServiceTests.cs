using AutoFixture;
using AutoFixture.AutoMoq;
using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Services;
using CoreService.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace CoreService.Tests.Services;

public class AvailabilityValidationServiceTests
{
    private readonly IFixture _fixture;
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly AvailabilityValidationService _service;

    public AvailabilityValidationServiceTests()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization());
        _mockContext = new Mock<IApplicationDbContext>();
        _service = new AvailabilityValidationService(_mockContext.Object);
    }

    [Fact]
    public async Task ValidateAsync_WithValidRequest_ShouldNotThrow()
    {
        // Arrange
        var request = _fixture.Build<CalculateAvailabilityRequest>()
            .With(x => x.UserId, "user123")
            .With(x => x.ServiceId, "service123")
            .With(x => x.Duration, 60)
            .With(x => x.BufferMinutos, 15)
            .With(x => x.Date, DateTime.Today.AddDays(1))
            .Create();

        var professionalServices = new List<ProfessionalService>
        {
            new() { UserId = "user123", ServiceId = "service123" }
        }.AsQueryable();

        var availabilityRules = new List<ProfessionalAvailabilityRule>
        {
            new() { UserId = "user123", DayOfWeek = (int)request.Date.DayOfWeek, MinimumNoticeHours = 1 }
        }.AsQueryable();

        var mockProfessionalServicesDbSet = CreateMockDbSet(professionalServices);
        var mockAvailabilityRulesDbSet = CreateMockDbSet(availabilityRules);

        _mockContext.Setup(x => x.ProfessionalServices).Returns(mockProfessionalServicesDbSet.Object);
        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockAvailabilityRulesDbSet.Object);

        // Act & Assert
        await _service.Invoking(s => s.ValidateAsync(request))
            .Should().NotThrowAsync();
    }

    [Theory]
    [InlineData("", "service123", 60, null, "UserId é obrigatório")]
    [InlineData("user123", "", 60, null, "ServiceId é obrigatório")]
    [InlineData("user123", "service123", 0, null, "Duration deve ser maior que 0")]
    [InlineData("user123", "service123", -1, null, "Duration deve ser maior que 0")]
    [InlineData("user123", "service123", 60, -1, "BufferMinutos deve ser maior ou igual a 0")]
    public async Task ValidateAsync_WithInvalidBasicParameters_ShouldThrowArgumentException(
        string userId, string serviceId, int duration, int? bufferMinutos, string expectedMessage)
    {
        // Arrange
        var request = new CalculateAvailabilityRequest
        {
            UserId = userId,
            ServiceId = serviceId,
            Duration = duration,
            BufferMinutos = bufferMinutos,
            Date = DateTime.Today.AddDays(1)
        };

        // Act & Assert
        await _service.Invoking(s => s.ValidateAsync(request))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage($"{expectedMessage}*");
    }

    [Fact]
    public async Task ValidateAsync_WithPastDate_ShouldThrowArgumentException()
    {
        // Arrange
        var request = _fixture.Build<CalculateAvailabilityRequest>()
            .With(x => x.UserId, "user123")
            .With(x => x.ServiceId, "service123")
            .With(x => x.Duration, 60)
            .With(x => x.BufferMinutos, (int?)null)
            .With(x => x.Date, DateTime.Today.AddDays(-1))
            .Create();

        // Act & Assert
        await _service.Invoking(s => s.ValidateAsync(request))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage("Date não pode ser no passado*");
    }

    [Fact]
    public async Task ValidateAsync_WhenProfessionalDoesNotOfferService_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var request = _fixture.Build<CalculateAvailabilityRequest>()
            .With(x => x.UserId, "user123")
            .With(x => x.ServiceId, "service123")
            .With(x => x.Duration, 60)
            .With(x => x.BufferMinutos, (int?)null)
            .With(x => x.Date, DateTime.Today.AddDays(1))
            .Create();

        var professionalServices = new List<ProfessionalService>().AsQueryable();
        var mockProfessionalServicesDbSet = CreateMockDbSet(professionalServices);
        _mockContext.Setup(x => x.ProfessionalServices).Returns(mockProfessionalServicesDbSet.Object);

        // Act & Assert
        await _service.Invoking(s => s.ValidateAsync(request))
            .Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Profissional user123 não oferece o serviço service123");
    }

    [Fact]
    public async Task ValidateAsync_WhenRequestDateViolatesMinimumNotice_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var requestDate = DateTime.Now.AddMinutes(30); // Less than minimum notice
        var request = _fixture.Build<CalculateAvailabilityRequest>()
            .With(x => x.UserId, "user123")
            .With(x => x.ServiceId, "service123")
            .With(x => x.Duration, 60)
            .With(x => x.BufferMinutos, (int?)null)
            .With(x => x.Date, requestDate)
            .Create();

        var professionalServices = new List<ProfessionalService>
        {
            new() { UserId = "user123", ServiceId = "service123" }
        }.AsQueryable();

        var availabilityRules = new List<ProfessionalAvailabilityRule>
        {
            new() { UserId = "user123", DayOfWeek = (int)requestDate.DayOfWeek, MinimumNoticeHours = 2 }
        }.AsQueryable();

        var mockProfessionalServicesDbSet = CreateMockDbSet(professionalServices);
        var mockAvailabilityRulesDbSet = CreateMockDbSet(availabilityRules);

        _mockContext.Setup(x => x.ProfessionalServices).Returns(mockProfessionalServicesDbSet.Object);
        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockAvailabilityRulesDbSet.Object);

        // Act & Assert
        await _service.Invoking(s => s.ValidateAsync(request))
            .Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Agendamento deve ser feito com pelo menos 2 horas de antecedência");
    }

    [Fact]
    public async Task ValidateAsync_WhenNoAvailabilityRuleForDay_ShouldNotThrowForMinimumNotice()
    {
        // Arrange
        var request = _fixture.Build<CalculateAvailabilityRequest>()
            .With(x => x.UserId, "user123")
            .With(x => x.ServiceId, "service123")
            .With(x => x.Duration, 60)
            .With(x => x.BufferMinutos, (int?)null)
            .With(x => x.Date, DateTime.Today.AddDays(1))
            .Create();

        var professionalServices = new List<ProfessionalService>
        {
            new() { UserId = "user123", ServiceId = "service123" }
        }.AsQueryable();

        var availabilityRules = new List<ProfessionalAvailabilityRule>().AsQueryable();

        var mockProfessionalServicesDbSet = CreateMockDbSet(professionalServices);
        var mockAvailabilityRulesDbSet = CreateMockDbSet(availabilityRules);

        _mockContext.Setup(x => x.ProfessionalServices).Returns(mockProfessionalServicesDbSet.Object);
        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockAvailabilityRulesDbSet.Object);

        // Act & Assert
        await _service.Invoking(s => s.ValidateAsync(request))
            .Should().NotThrowAsync();
    }

    [Fact]
    public async Task ValidateAsync_WhenRequestDateMeetsMinimumNotice_ShouldNotThrow()
    {
        // Arrange
        var requestDate = DateTime.Now.AddHours(3); // More than minimum notice
        var request = _fixture.Build<CalculateAvailabilityRequest>()
            .With(x => x.UserId, "user123")
            .With(x => x.ServiceId, "service123")
            .With(x => x.Duration, 60)
            .With(x => x.BufferMinutos, (int?)null)
            .With(x => x.Date, requestDate)
            .Create();

        var professionalServices = new List<ProfessionalService>
        {
            new() { UserId = "user123", ServiceId = "service123" }
        }.AsQueryable();

        var availabilityRules = new List<ProfessionalAvailabilityRule>
        {
            new() { UserId = "user123", DayOfWeek = (int)requestDate.DayOfWeek, MinimumNoticeHours = 2 }
        }.AsQueryable();

        var mockProfessionalServicesDbSet = CreateMockDbSet(professionalServices);
        var mockAvailabilityRulesDbSet = CreateMockDbSet(availabilityRules);

        _mockContext.Setup(x => x.ProfessionalServices).Returns(mockProfessionalServicesDbSet.Object);
        _mockContext.Setup(x => x.ProfessionalAvailabilityRules).Returns(mockAvailabilityRulesDbSet.Object);

        // Act & Assert
        await _service.Invoking(s => s.ValidateAsync(request))
            .Should().NotThrowAsync();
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

        return mockSet;
    }
}