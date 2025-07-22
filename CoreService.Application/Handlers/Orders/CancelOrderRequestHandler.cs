using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Pedidos;

public class CancelOrderRequestHandler : IRequestHandler<CancelOrderRequest>
{
    private readonly IApplicationDbContext _context;

    public CancelOrderRequestHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(CancelOrderRequest request, CancellationToken cancellationToken)
    {
        var pedido = await _context.Set<Order>()
            .FirstOrDefaultAsync(p => p.Id == request.OrderId, cancellationToken);

        if (pedido == null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        if (pedido.Status != OrderStatusEnum.InProgress)
            throw new InvalidOperationException("Só é possível cancelar pedidos em andamento.");

        pedido.Status = OrderStatusEnum.Cancel;
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}