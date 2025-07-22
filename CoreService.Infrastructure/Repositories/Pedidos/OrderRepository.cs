using CoreService.Application.Common.Interfaces;
using CoreService.Domain.Entities;
using CoreService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Infrastructure.Repositories.Pedidos;

public class OrderRepository : IOrderRepository
{
    private readonly IApplicationDbContext _context;

    public OrderRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Order> ObterPedidoComItensAsync(string id, CancellationToken cancellationToken)
    {
        return await _context.Orders
            .Include(p => p.OrderItems)
            .AsNoTracking() // ← Impede o EF de montar as relações navegáveis
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public void RemoveItem(OrderItem orderItem)
    {
        _context.OrderItems.Remove(orderItem);
    }

    public Task Update(Order order, CancellationToken cancellationToken)
    {
        _context.Orders.Update(order);
        return SaveAsync(order, cancellationToken);
    }

    public async Task SaveAsync(Order order, CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}