
using CoreService.Domain.Entities;

namespace CoreService.Domain.Interfaces;

public interface IOrderRepository
{
    Task<Order> ObterPedidoComItensAsync(string requestPedidoId, CancellationToken cancellationToken);
    void RemoveItem(OrderItem orderItem);
    Task Update(Order order, CancellationToken cancellationToken);
    Task SaveAsync(Order order, CancellationToken isAny);
}