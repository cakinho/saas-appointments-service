using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Pedidos;

public class UpdateItemPedidoHandler : IRequestHandler<UpdateItemPedidoRequest>
{
    private readonly IApplicationDbContext _context;

    public UpdateItemPedidoHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateItemPedidoRequest request, CancellationToken cancellationToken)
    {
        var item = await _context.Set<OrderItem>()
            .FirstOrDefaultAsync(i => i.OrderId == request.OrderId && i.Id == request.ItemId, cancellationToken);

        if (item == null)
            throw new KeyNotFoundException("Item não encontrado.");

        item.Quantify = request.Quantify;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}