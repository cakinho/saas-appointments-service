using CoreService.Application.Interfaces.Pedido;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Interfaces;

namespace CoreService.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICatalogRepository _catalogRepository;

    public PedidoService(IOrderRepository orderRepository, ICatalogRepository catalogRepository)
    {
        _orderRepository = orderRepository;
        _catalogRepository = catalogRepository;
    }

    public async Task AtualizarItensPedidoAsync(string pedidoId, List<UpdateOrderItemsDto> itensAtualizados, CancellationToken cancellationToken)
    {
        var pedido = await _orderRepository.ObterPedidoComItensAsync(pedidoId, cancellationToken);

        // if (pedido == null)
        //     throw new NotFoundException("Pedido não encontrado.");
        //
        // if (pedido.Status != StatusPedido.EmAndamento)
        //     throw new BusinessException("Somente pedidos em andamento podem ser editados.");

        var novosCatalogoIds = itensAtualizados.Select(i => i.CatalogId).ToHashSet();

        // Remover itens desmarcados
        var itensParaRemover = pedido.OrderItems
            .Where(i => !novosCatalogoIds.Contains(i.CatalogId))
            .ToList();

        foreach (var item in itensParaRemover)
            _orderRepository.RemoveItem(item);

        foreach (var itemAtualizado in itensAtualizados)
        {
            var existente = pedido.OrderItems
                .FirstOrDefault(i => i.CatalogId == itemAtualizado.CatalogId);
            var catalogo = await _catalogRepository.ObterPorIdAsync(itemAtualizado.CatalogId);

            if (existente != null)
            {
                existente.Quantify = itemAtualizado.Quantify;
                catalogo.ReduzirEstoque(itemAtualizado.Quantify);
            }
            else
            {
                // if (catalogo == null)
                //     throw new BusinessException("Item do catálogo inválido.");

                catalogo.AumentarEstoque(itemAtualizado.Quantify);
                await _catalogRepository.AtualizarAsync(catalogo, cancellationToken);

                pedido.OrderItems.Add(new OrderItem
                {
                    OrderId = pedido.Id,
                    CatalogId = catalogo.Id,
                    Quantify = itemAtualizado.Quantify,
                    UnitPrice = catalogo.Price
                });
            }
        }

        await _orderRepository.Update(pedido, cancellationToken);
    }
}
