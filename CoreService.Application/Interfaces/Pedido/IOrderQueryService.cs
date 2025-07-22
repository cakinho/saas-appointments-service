namespace CoreService.Application.Interfaces.Pedido;

public interface IOrderQueryService
{
    IQueryable<Domain.Entities.Order> BuscarTodosPedidosEmAndamentoAsync(CancellationToken cancellationToken);
}