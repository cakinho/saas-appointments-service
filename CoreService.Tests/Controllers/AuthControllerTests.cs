using AutoFixture;
using CoreService.API.Controllers;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CoreService.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IMediator> _mockMediator;
    private readonly AuthController _sut;
    private readonly IFixture _fixture;

    public AuthControllerTests()
    {
        _fixture = new Fixture();
        _mockMediator = new Mock<IMediator>();
        _sut = new AuthController(_mockMediator.Object);
    }

    [Fact(DisplayName = "Login_GivenValidRequest_ShouldReturn200AndLoginResponse")]
    public async Task Login_GivenValidRequest_ShouldReturn200AndLoginResponse()
    {
        // Arrange
        var loginRequest = _fixture.Create<LoginRequest>();
        var loginResponse = _fixture.Create<LoginResponse>();

        _mockMediator.Setup(m => m.Send(It.IsAny<LoginRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(loginResponse);

        // Act
        var result = await _sut.Login(loginRequest);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.Value.Should().BeOfType<LoginResponse>();
        okResult.Value.Should().Be(loginResponse);

        _mockMediator.Verify(m => m.Send(It.Is<LoginRequest>(r =>
            r.Email == loginRequest.Email &&
            r.Password == loginRequest.Password
        ), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact(DisplayName = "Login_GivenMediatorThrowsException_ShouldThrow")]
    public async Task Login_GivenMediatorThrowsException_ShouldThrow()
    {
        // Arrange
        var request = _fixture.Create<LoginRequest>();

        _mockMediator
            .Setup(m => m.Send(It.IsAny<LoginRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Erro ao autenticar"));

        // Act
        var act = async () => await _sut.Login(request);

        // Assert
        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Erro ao autenticar");

        _mockMediator.Verify(m => m.Send(It.IsAny<LoginRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}