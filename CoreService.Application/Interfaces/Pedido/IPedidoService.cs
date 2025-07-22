using CoreService.Application.Requests;

namespace CoreService.Application.Interfaces.Pedido;

public interface IPedidoService
{
    Task AtualizarItensPedidoAsync(string requestPedidoId, List<UpdateOrderItemsDto> requestItensAtualizados,
        CancellationToken cancellationToken);
}