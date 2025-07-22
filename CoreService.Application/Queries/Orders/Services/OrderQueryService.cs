using CoreService.Application.Interfaces.Pedido;
using CoreService.Domain.Entities;
using CoreService.Domain.Interfaces.Queries.Pedidos;

namespace CoreService.Application.Queries.Orders.Services;

public class OrderQueryService : IOrderQueryService
{
    private readonly IOrderQueryRepository _repository;

    public OrderQueryService(IOrderQueryRepository repository)
    {
        _repository = repository;
    }

    public IQueryable<Order> BuscarTodosPedidosEmAndamentoAsync(CancellationToken cancellationToken)
    {
        return _repository.BuscarTodosPedidosEmAndamentoAsync(cancellationToken);
    }
}