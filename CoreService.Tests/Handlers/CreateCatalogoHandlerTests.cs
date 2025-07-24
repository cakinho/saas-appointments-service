using CoreService.Application.Common.Interfaces;
using CoreService.Application.Handlers.Catalog;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using FluentAssertions;
using Moq;

namespace CoreService.Tests.Handlers;

public class CreateCatalogoHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<IUserContextService> _userContextServiceMock;
    private readonly CreateCatalogoHandler _sut; // System under test

    public CreateCatalogoHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _userContextServiceMock = new Mock<IUserContextService>();
        
        // Setup do mock para retornar um BusinessId válido
        _userContextServiceMock.Setup(x => x.BusinessId).Returns("test-business-id");
        
        _sut = new CreateCatalogoHandler(_contextMock.Object, _userContextServiceMock.Object);
    }

    [Fact]
    public async Task CreateCatalogo_GivenValidRequest_ShouldPersistirCatalogoComPropriedadesCorretas()
    {
        // Arrange
        var request = new CreateCatalogRequest
        {
            Name = "Corte masculino",
            UnitValue = 50,
            Type = CatalogTypeEnum.Service,
            Stock = 10
        };

        Catalog? catalogoPersistido = null;

        _contextMock
            .Setup(x => x.AddAsync(It.IsAny<Catalog>(), It.IsAny<CancellationToken>()))
            .Callback<Catalog, CancellationToken>((c, _) => catalogoPersistido = c)
            .Returns(Task.CompletedTask);

        _contextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var resultId = await _sut.Handle(request, CancellationToken.None);

        // Assert
        catalogoPersistido.Should().NotBeNull();
        catalogoPersistido!.Name.Should().Be("Corte masculino");
        catalogoPersistido.Price.Should().Be(50);
        catalogoPersistido.Type.Should().Be(CatalogTypeEnum.Service);
        catalogoPersistido.Stock.Should().Be(10);
        catalogoPersistido.Id.Should().NotBeNullOrWhiteSpace();

        resultId.Should().Be(catalogoPersistido.Id);

        _contextMock.Verify(x => x.AddAsync(It.IsAny<Catalog>(), It.IsAny<CancellationToken>()), Times.Once);
        _contextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
