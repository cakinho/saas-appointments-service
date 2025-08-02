using AutoFixture;
using AutoFixture.AutoMoq;
using CoreService.Application.Handlers.Availability;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using CoreService.Application.DTOs;
using FluentAssertions;
using Moq;

namespace CoreService.Tests.Handlers;

public class CalculateAvailabilityHandlerTests
{
    private readonly IFixture _fixture;
    private readonly Mock<IAvailabilityCalculationService> _mockCalculationService;
    private readonly Mock<IAvailabilityValidationService> _mockValidationService;
    private readonly CalculateAvailabilityHandler _handler;

    public CalculateAvailabilityHandlerTests()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization());
        _mockCalculationService = new Mock<IAvailabilityCalculationService>();
        _mockValidationService = new Mock<IAvailabilityValidationService>();
        _handler = new CalculateAvailabilityHandler(_mockCalculationService.Object, _mockValidationService.Object);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldReturnAvailabilityResponse()
    {
        // Arrange
        var request = _fixture.Build<CalculateAvailabilityRequest>()
            .With(x => x.UserId, "user123")
            .With(x => x.ServiceId, "service123")
            .With(x => x.Duration, 60)
            .With(x => x.BufferMinutos, 15)
            .With(x => x.Date, DateTime.Today.AddDays(1))
            .Create();

        var expectedResponse = new AvailabilityResponse
        {
            AvailableSlots = new List<TimeSlot>
            {
                new() { StartTime = "09:00", EndTime = "10:15" },
                new() { StartTime = "10:15", EndTime = "11:30" }
            }
        };

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCalculationService
            .Setup(x => x.CalculateAvailabilityAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.AvailableSlots.Should().HaveCount(2);
        result.AvailableSlots[0].StartTime.Should().Be("09:00");
        result.AvailableSlots[0].EndTime.Should().Be("10:15");
        result.AvailableSlots[1].StartTime.Should().Be("10:15");
        result.AvailableSlots[1].EndTime.Should().Be("11:30");

        _mockValidationService.Verify(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
        _mockCalculationService.Verify(x => x.CalculateAvailabilityAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenValidationThrowsArgumentException_ShouldRethrowArgumentException()
    {
        // Arrange
        var request = _fixture.Create<CalculateAvailabilityRequest>();
        var validationException = new ArgumentException("Parâmetro inválido");

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(validationException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(request, CancellationToken.None));

        exception.Message.Should().Be("Parâmetro inválido");
        _mockCalculationService.Verify(x => x.CalculateAvailabilityAsync(It.IsAny<CalculateAvailabilityRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenValidationThrowsKeyNotFoundException_ShouldRethrowKeyNotFoundException()
    {
        // Arrange
        var request = _fixture.Create<CalculateAvailabilityRequest>();
        var notFoundException = new KeyNotFoundException("Usuário não encontrado");

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(notFoundException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            _handler.Handle(request, CancellationToken.None));

        exception.Message.Should().Be("Usuário não encontrado");
        _mockCalculationService.Verify(x => x.CalculateAvailabilityAsync(It.IsAny<CalculateAvailabilityRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCalculationThrowsArgumentException_ShouldRethrowArgumentException()
    {
        // Arrange
        var request = _fixture.Create<CalculateAvailabilityRequest>();
        var calculationException = new ArgumentException("Erro no cálculo");

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCalculationService
            .Setup(x => x.CalculateAvailabilityAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(calculationException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(request, CancellationToken.None));

        exception.Message.Should().Be("Erro no cálculo");
        _mockValidationService.Verify(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCalculationThrowsKeyNotFoundException_ShouldRethrowKeyNotFoundException()
    {
        // Arrange
        var request = _fixture.Create<CalculateAvailabilityRequest>();
        var notFoundException = new KeyNotFoundException("Serviço não encontrado");

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCalculationService
            .Setup(x => x.CalculateAvailabilityAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(notFoundException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            _handler.Handle(request, CancellationToken.None));

        exception.Message.Should().Be("Serviço não encontrado");
        _mockValidationService.Verify(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCalculationThrowsInvalidOperationException_ShouldThrowArgumentException()
    {
        // Arrange
        var request = _fixture.Create<CalculateAvailabilityRequest>();
        var invalidOperationException = new InvalidOperationException("Operação inválida");

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCalculationService
            .Setup(x => x.CalculateAvailabilityAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(invalidOperationException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(request, CancellationToken.None));

        exception.Message.Should().Be("Operação inválida");
        exception.InnerException.Should().Be(invalidOperationException);
        _mockValidationService.Verify(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUnexpectedExceptionOccurs_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var request = _fixture.Create<CalculateAvailabilityRequest>();
        var unexpectedException = new Exception("Erro inesperado");

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCalculationService
            .Setup(x => x.CalculateAvailabilityAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(unexpectedException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _handler.Handle(request, CancellationToken.None));

        exception.Message.Should().Be("Erro interno ao calcular disponibilidade");
        exception.InnerException.Should().Be(unexpectedException);
        _mockValidationService.Verify(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyAvailableSlots_ShouldReturnEmptyResponse()
    {
        // Arrange
        var request = _fixture.Create<CalculateAvailabilityRequest>();
        var expectedResponse = new AvailabilityResponse
        {
            AvailableSlots = new List<TimeSlot>()
        };

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mockCalculationService
            .Setup(x => x.CalculateAvailabilityAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.AvailableSlots.Should().BeEmpty();
        _mockValidationService.Verify(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
        _mockCalculationService.Verify(x => x.CalculateAvailabilityAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithCancellationToken_ShouldPassTokenToServices()
    {
        // Arrange
        var request = _fixture.Create<CalculateAvailabilityRequest>();
        var cancellationToken = new CancellationToken();
        var expectedResponse = new AvailabilityResponse();

        _mockValidationService
            .Setup(x => x.ValidateAsync(request, cancellationToken))
            .Returns(Task.CompletedTask);

        _mockCalculationService
            .Setup(x => x.CalculateAvailabilityAsync(request, cancellationToken))
            .ReturnsAsync(expectedResponse);

        // Act
        await _handler.Handle(request, cancellationToken);

        // Assert
        _mockValidationService.Verify(x => x.ValidateAsync(request, cancellationToken), Times.Once);
        _mockCalculationService.Verify(x => x.CalculateAvailabilityAsync(request, cancellationToken), Times.Once);
    }
}