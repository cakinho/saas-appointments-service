using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Orders;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserAccessor _userAccessor;

    public CreateOrderHandler(IApplicationDbContext context, IUserAccessor userAccessor)
    {
        _context = context;
        _userAccessor = userAccessor;
    }

    public async Task<string> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var barbeiroId = _userAccessor.GetUserId();

        // Cria o pedido
        var pedido = new Order
        {
            ClientId = request.ClienteId,
            BarberId = barbeiroId,
            Status = OrderStatusEnum.InProgress,
            OrderItems = []
        };

        if (request.Itens == null || request.Itens.Count == 0)
        {
            throw new ArgumentException("O pedido deve conter pelo menos um item.");
        }

        if (request.Itens != null && request.Itens.Count != 0)
        {
            var catalogos = await _context.Catalogs
                .Where(c => request.Itens.Select(i => i.CatalogId).Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, cancellationToken);

            foreach (var item in request.Itens)
            {
                if (!catalogos.TryGetValue(item.CatalogId, out var catalogo)) continue;

                pedido.OrderItems.Add(new OrderItem
                {
                    CatalogId = item.CatalogId,
                    Quantify = item.Quantidade,
                    UnitPrice = catalogo.Price
                });
            }
        }

        _context.Orders.Add(pedido);
        await _context.SaveChangesAsync(cancellationToken);

        return pedido.Id;
    }
}