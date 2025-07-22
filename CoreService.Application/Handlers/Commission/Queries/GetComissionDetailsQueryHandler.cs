using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Commission.DTOS;
using CoreService.Application.Queries.Commission.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Commission.Queries;

public class GetComissionDetailsQueryHandler : IRequestHandler<GetComissionDetailsQuery, ComissaoDetalhadaDto>
{
    private readonly IApplicationDbContext _context;

    public GetComissionDetailsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ComissaoDetalhadaDto> Handle(GetComissionDetailsQuery request,
        CancellationToken cancellationToken)
    {
        var comissao = await _context.Commissions
            .FirstOrDefaultAsync(c => c.Id == request.ComissaoId, cancellationToken);

        if (comissao == null)
            throw new KeyNotFoundException("Comissão não encontrada.");

        var pedido = await _context.Orders
            .Include(p => p.OrderItems)
            .FirstOrDefaultAsync(p => p.Id == comissao.OrderId, cancellationToken);

        if (pedido == null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        var cliente = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == pedido.ClientId, cancellationToken);

        var catalogos = await _context.Catalogs
            .Where(c => pedido.OrderItems.Select(i => i.CatalogId).Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var itens = pedido.OrderItems.Select(i =>
        {
            var catalogo = catalogos[i.CatalogId];
            return new ComissaoItemDto
            {
                NameItem = catalogo.Name,
                Type = catalogo.Type.ToString(),
                Quantify = i.Quantify,
                PriceUnit = i.UnitPrice,
                CommissionValue = i.CommissionValue
            };
        }).ToList();

        return new ComissaoDetalhadaDto
        {
            OrderId = pedido.Id,
            NameClient = cliente?.Name ?? "Desconhecido",
            DataPedido = pedido.CreatedAt,
            GrossOrderValue = pedido.TotalValue,
            TotalCommissionAmount = comissao.TotalValue,
            Itens = itens
        };
    }
}