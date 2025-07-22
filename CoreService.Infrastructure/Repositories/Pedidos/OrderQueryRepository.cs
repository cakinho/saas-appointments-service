using CoreService.Domain.Enumerations;
using CoreService.Domain.Interfaces.Queries.Pedidos;
using CoreService.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Infrastructure.Repositories.Pedidos;

public class OrderQueryRepository : IOrderQueryRepository
{
    private readonly AppDbContext _context;

    public OrderQueryRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<Domain.Entities.Order> BuscarTodosPedidosEmAndamentoAsync(CancellationToken cancellationToken)
    {
        return _context.Orders
            .Include(p => p.Client)
            .Include(p => p.OrderItems)
            .Where(p => p.Status == OrderStatusEnum.InProgress);
    }

    public IQueryable<Domain.Entities.Order> BuscarTodosPedidos(CancellationToken cancellationToken)
    {
        return _context.Orders
            .Include(p => p.Client)
            .Include(p => p.OrderItems);
    }
}