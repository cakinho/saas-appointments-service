using CoreService.API.Controllers;
using CoreService.Application.Requests;
using CoreService.Domain.Enumerations;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CoreService.Tests.Controllers;

public class CatalogControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly CatalogController _controller;

    public CatalogControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new CatalogController(_mediatorMock.Object);
    }

    [Fact]
    public async Task CriarCatalogo_GivenRequisicaoValida_DeveRetornarCreatedComId()
    {
        // Arrange
        var request = new CreateCatalogRequest
        {
            Name = "Barba completa",
            UnitValue = 35,
            Type = CatalogTypeEnum.Service,
            Stock = 5
        };

        var idGerado = "catalogo-123";
        _mediatorMock.Setup(m => m.Send(request, default)).ReturnsAsync(idGerado);

        // Act
        var result = await _controller.Criar(request);

        // Assert
        var createdResult = result as CreatedAtActionResult;

        createdResult.Should().NotBeNull();
        createdResult!.ActionName.Should().Be(nameof(_controller.Criar));
        createdResult.RouteValues.Should().ContainKey("id").WhoseValue.Should().Be(idGerado);
        createdResult.Value.Should().Be(idGerado);

        _mediatorMock.Verify(m => m.Send(request, default), Times.Once);
    }
}