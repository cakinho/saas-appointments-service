using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Orders.Dtos;
using CoreService.Application.Queries.Orders.Requests;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Pedidos;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDetailsDto>
{
    private readonly IApplicationDbContext _context;

    public GetOrderByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDetailsDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        // Buscar o pedido e incluir os itens
        var pedido = await _context.Set<Order>()
            .Include(p => p.OrderItems)
            .FirstOrDefaultAsync(p => p.Id == request.PedidoId, cancellationToken);

        if (pedido == null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        // Buscar o cliente
        var cliente = await _context.Set<Domain.Entities.Client>()
            .FirstOrDefaultAsync(c => c.Id == pedido.ClientId, cancellationToken);

        // Buscar os itens do catálogo usados neste pedido
        var catalogoIds = pedido.OrderItems.Select(i => i.CatalogId).Distinct().ToList();

        var catalogo = await _context.Set<Domain.Entities.Catalog>()
            .Where(c => catalogoIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        // Montar os itens para retorno
        var itensDto = pedido.OrderItems.Select(item =>
        {
            var cat = catalogo.ContainsKey(item.CatalogId) ? catalogo[item.CatalogId] : null;

            return new OrderItemDto
            {
                CatalogId = item.CatalogId,
                Name = cat?.Name ?? "Item",
                Type = cat?.Type.ToString() ?? "Desconhecido",
                UnitPrice = item.UnitPrice,
                Quantify = item.Quantify,
                TotalValue = item.TotalValue
            };
        }).ToList();

        return new OrderDetailsDto
        {
            Id = pedido.Id,
            ClienteId = pedido.ClientId,
            ClientName = cliente?.Name ?? "Cliente não encontrado",
            Date = pedido.CreatedAt,
            Status = pedido.Status.ToString(),
            TotalValue = pedido.TotalValue,
            Commission = pedido.TotalCommission,
            OrderItens = itensDto
        };
    }
}