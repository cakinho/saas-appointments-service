using AutoFixture;
using CoreService.API.Controllers;
using CoreService.Application.Requests;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CoreService.Tests.Controllers;

public class UserBarberControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly UserBarberController _sut;
    private readonly IFixture _fixture;

    public UserBarberControllerTests()
    {
        _fixture = new Fixture();
        _mediatorMock = new Mock<IMediator>();
        _sut = new UserBarberController(_mediatorMock.Object);
    }

    [Fact]
    public async Task CadastrarBarbeiro_ShouldReturnCreatedAtAction_WhenSuccessful()
    {
        // Arrange
        var request = _fixture.Create<CreateBarberRequest>();
        var generatedId = Guid.NewGuid().ToString();

        _mediatorMock.Setup(m => m.Send(request, default)).ReturnsAsync(generatedId);

        // Act
        var result = await _sut.CreateBarber(request);

        // Assert
        result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result as CreatedAtActionResult;
        createdResult!.ActionName.Should().Be(nameof(_sut.CreateBarber));
        createdResult.RouteValues!["id"].Should().Be(generatedId);
        createdResult.Value.Should().Be(generatedId);
    }

    [Fact]
    public async Task CadastrarComissao_ShouldReturnNoContent_WhenSuccessful()
    {
        // Arrange
        var barbeiroId = Guid.NewGuid().ToString();
        var request = _fixture.Build<CreateCommissionRequest>()
                              .Without(r => r.BarbeiroId) // será preenchido pelo controller
                              .Create();

        _mediatorMock.Setup(m => m.Send(It.Is<CreateCommissionRequest>(r => r.BarbeiroId == barbeiroId), default))
            .Returns(Task.FromResult(Unit.Value));

        // Act
        var result = await _sut.CadastrarComissao(barbeiroId, request);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        request.BarbeiroId.Should().Be(barbeiroId); // garante que foi setado corretamente
    }

    [Fact]
    public async Task Atualizar_ShouldReturnBadRequest_WhenIdsDoNotMatch()
    {
        // Arrange
        var urlId = "123";
        var request = _fixture.Build<UpdateBarberRequest>()
                              .With(r => r.Id, "456")
                              .Create();

        // Act
        var result = await _sut.Update(urlId, request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = result as BadRequestObjectResult;
        badRequest!.Value.Should().Be("ID da URL difere do corpo da requisição.");
    }

    [Fact]
    public async Task Atualizar_ShouldReturnNoContent_WhenIdsMatch()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var request = _fixture.Build<UpdateBarberRequest>()
                              .With(r => r.Id, id)
                              .Create();

        _mediatorMock.Setup(m => m.Send(request, default)).Returns(Task.FromResult(Unit.Value));

        // Act
        var result = await _sut.Update(id, request);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }
}
