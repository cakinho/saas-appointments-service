using CoreService.Application.Interfaces.Pedido;
using CoreService.Application.Requests;
using MediatR;

namespace CoreService.Application.Handlers.Orders.Commands;

public class UpdateItensPedidoHandler : IRequestHandler<UpdateOrderItemsRequest>
{
    private readonly IPedidoService _pedidoService;

    public UpdateItensPedidoHandler(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    public async Task<Unit> Handle(UpdateOrderItemsRequest request, CancellationToken cancellationToken)
    {
        await _pedidoService.AtualizarItensPedidoAsync(request.OrderId, request.UpdateOrderItems, cancellationToken);

        return Unit.Value;
    }
}