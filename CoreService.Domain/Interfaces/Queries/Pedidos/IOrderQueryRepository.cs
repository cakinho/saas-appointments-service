using CoreService.Domain.Entities;

namespace CoreService.Domain.Interfaces.Queries.Pedidos;

public interface IOrderQueryRepository
{
    IQueryable<Order> BuscarTodosPedidosEmAndamentoAsync(CancellationToken cancellationToken);
    IQueryable<Order> BuscarTodosPedidos(CancellationToken cancellationToken);
}