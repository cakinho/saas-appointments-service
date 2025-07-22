using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Pedidos;

public class AddItemOrderHandler : IRequestHandler<AddOrderItemRequest>
{
    private readonly IApplicationDbContext _context;

    public AddItemOrderHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(AddOrderItemRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CatalogId))
            throw new ArgumentException("O campo CatalogoId é obrigatório.");

        var pedido = await _context.Set<Order>()
            .Include(p => p.OrderItems)
            .FirstOrDefaultAsync(p => p.Id == request.OrderId, cancellationToken);

        if (pedido == null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        if (pedido.Status != OrderStatusEnum.InProgress)
            throw new InvalidOperationException("Só é possível adicionar itens em pedidos em andamento.");

        var catalogo = await _context.Set<Domain.Entities.Catalog>()
            .FirstOrDefaultAsync(c => c.Id == request.CatalogId, cancellationToken);

        if (catalogo == null)
            throw new ArgumentException("Item de catálogo não encontrado.");

        var item = new OrderItem
        {
            OrderId = request.OrderId,
            CatalogId = request.CatalogId,
            UnitPrice = request.UnitPrice,
            Quantify = request.Quantify
        };

        await _context.AddAsync(item, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
