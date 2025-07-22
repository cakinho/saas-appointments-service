using AutoFixture;
using AutoFixture.AutoMoq;
using CoreService.Application.Requests;
using CoreService.Application.Services;
using CoreService.Domain.Entities;
using CoreService.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CoreService.Tests.Services;


public class PedidoServiceTests
{
    private readonly IFixture _fixture;
    private readonly Mock<IOrderRepository> _pedidoRepoMock;
    private readonly Mock<ICatalogRepository> _catalogoRepoMock;
    private readonly PedidoService _sut;

    public PedidoServiceTests()
    {
        _fixture = new Fixture().Customize(new AutoMoqCustomization());
        _pedidoRepoMock = new Mock<IOrderRepository>();
        _catalogoRepoMock = new Mock<ICatalogRepository>();
        _sut = new PedidoService(_pedidoRepoMock.Object, _catalogoRepoMock.Object);
    }

    [Fact]
    public async Task AtualizarItensPedidoAsync_GivenItemExistente_ShouldAtualizarQuantidadeSemAlterarPrecoUnitario()
    {
        // Arrange
        var pedidoId = Guid.NewGuid().ToString();
        var catalogoId = Guid.NewGuid().ToString();

        var itemPedido = new OrderItem
        {
            OrderId = pedidoId,
            CatalogId = catalogoId,
            Quantify = 1,
            UnitPrice = 100
        };

        var pedido = new Order
        {
            Id = pedidoId,
            OrderItems = new List<OrderItem> { itemPedido }
        };

        var catalogo = new Catalog
        {
            Id = catalogoId,
            Price = 120,
            Stock = 10
        };

        var dto = new List<UpdateOrderItemsDto>
        {
            new() { CatalogId = catalogoId, Quantify = 3 }
        };

        _pedidoRepoMock.Setup(x => x.ObterPedidoComItensAsync(pedidoId, It.IsAny<CancellationToken>())).ReturnsAsync(pedido);
        _catalogoRepoMock.Setup(x => x.ObterPorIdAsync(catalogoId)).ReturnsAsync(catalogo);

        // Act
        await _sut.AtualizarItensPedidoAsync(pedidoId, dto, CancellationToken.None);

        // Assert
        var itemAtualizado = pedido.OrderItems.First();

        itemAtualizado.OrderId.Should().Be(pedidoId);
        itemAtualizado.CatalogId.Should().Be(catalogoId);
        itemAtualizado.Quantify.Should().Be(3);
        itemAtualizado.UnitPrice.Should().Be(100); // mantém valor antigo

        catalogo.Stock.Should().Be(7); // 10 - 3

        _pedidoRepoMock.Verify(x => x.Update(pedido, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AtualizarItensPedidoAsync_GivenItemInexistente_ShouldAdicionarNovoItemComValoresCorretos()
    {
        // Arrange
        var pedidoId = Guid.NewGuid().ToString();
        var novoCatalogoId = Guid.NewGuid().ToString();

        var pedido = new Order
        {
            Id = pedidoId,
            OrderItems = new List<OrderItem>()
        };

        var catalogo = new Catalog
        {
            Id = novoCatalogoId,
            Price = 150,
            Stock = 5
        };

        var dto = new List<UpdateOrderItemsDto>
        {
            new() { CatalogId = novoCatalogoId, Quantify = 2 }
        };

        _pedidoRepoMock.Setup(x => x.ObterPedidoComItensAsync(pedidoId, It.IsAny<CancellationToken>())).ReturnsAsync(pedido);
        _catalogoRepoMock.Setup(x => x.ObterPorIdAsync(novoCatalogoId)).ReturnsAsync(catalogo);

        // Act
        await _sut.AtualizarItensPedidoAsync(pedidoId, dto, CancellationToken.None);

        // Assert
        pedido.OrderItems.Should().HaveCount(1);

        var novoItem = pedido.OrderItems.First();
        novoItem.OrderId.Should().Be(pedidoId);
        novoItem.CatalogId.Should().Be(novoCatalogoId);
        novoItem.Quantify.Should().Be(2);
        novoItem.UnitPrice.Should().Be(150);

        catalogo.Stock.Should().Be(7); // 5 + 2

        _catalogoRepoMock.Verify(x => x.AtualizarAsync(catalogo, It.IsAny<CancellationToken>()), Times.Once);
        _pedidoRepoMock.Verify(x => x.Update(pedido, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AtualizarItensPedidoAsync_GivenItemRemovido_ShouldRemoverCorretamenteODesejado()
    {
        // Arrange
        var pedidoId = Guid.NewGuid().ToString();
        var antigoItemId = Guid.NewGuid().ToString();
        var novoItemId = Guid.NewGuid().ToString();

        var pedido = new Order
        {
            Id = pedidoId,
            OrderItems = new List<OrderItem>
            {
                new() { OrderId = pedidoId, CatalogId = antigoItemId, Quantify = 1, UnitPrice = 100 }
            }
        };

        var catalogo = new Catalog
        {
            Id = novoItemId,
            Price = 200,
            Stock = 8
        };

        var dto = new List<UpdateOrderItemsDto>
        {
            new() { CatalogId = novoItemId, Quantify = 1 }
        };

        _pedidoRepoMock.Setup(x => x.ObterPedidoComItensAsync(pedidoId, It.IsAny<CancellationToken>())).ReturnsAsync(pedido);
        _catalogoRepoMock.Setup(x => x.ObterPorIdAsync(novoItemId)).ReturnsAsync(catalogo);

        // Act
        await _sut.AtualizarItensPedidoAsync(pedidoId, dto, CancellationToken.None);

        // Assert
        _pedidoRepoMock.Verify(x => x.RemoveItem(It.Is<OrderItem>(i =>
            i.CatalogId == antigoItemId &&
            i.Quantify == 1 &&
            i.OrderId == pedidoId
        )), Times.Once);

        var novoItem = pedido.OrderItems.FirstOrDefault(i => i.CatalogId == novoItemId);
        novoItem.Should().NotBeNull();
        novoItem.Quantify.Should().Be(1);
        novoItem.UnitPrice.Should().Be(200);
        novoItem.OrderId.Should().Be(pedidoId);

        catalogo.Stock.Should().Be(9); // 8 + 1
    }

}