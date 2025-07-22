using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Pedidos;

public class FinishOrderHandler : IRequestHandler<CompleteOrder>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserAccessor _userAccessor;
    private readonly IMediator _mediator;

    public FinishOrderHandler(IApplicationDbContext context, IUserAccessor userAccessor, IMediator mediator)
    {
        _context = context;
        _userAccessor = userAccessor;
        _mediator = mediator;
    }

    public async Task<Unit> Handle(CompleteOrder request, CancellationToken cancellationToken)
    {
        var pedido = await _context.Set<Order>()
            .Include(p => p.OrderItems)
            .FirstOrDefaultAsync(p => p.Id == request.OrderId, cancellationToken);

        if (pedido == null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        if (pedido.Status != OrderStatusEnum.InProgress)
            throw new InvalidOperationException("Apenas pedidos em andamento podem ser finalizados.");

        var barbeiroId = _userAccessor.GetUserId();

        foreach (var item in pedido.OrderItems)
        {
            var catalogo = await _context.Set<Domain.Entities.Catalog>()
                .FirstOrDefaultAsync(c => c.Id == item.CatalogId, cancellationToken);

            if (catalogo == null)
                continue;

            var tipo = catalogo.Type;
            CommissionRuleType regraComissao = tipo == CatalogTypeEnum.Product 
                ? CommissionRuleType.Product 
                : CommissionRuleType.Service;

            var comissao = await _context.Set<CommissionRule>()
                .Where(c => c.UserId == barbeiroId &&
                            c.Type == regraComissao &&
                            c.Status == CommissionRuleStatus.Active)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            decimal percentual = comissao?.Percentual ?? 0m;

            item.CommissionValue = Math.Round(item.UnitPrice * item.Quantify * (percentual / 100), 2);
        }

        pedido.Status = OrderStatusEnum.Finalizado;
        pedido.TotalCommission = pedido.OrderItems.Sum(i => i.CommissionValue);

        await _context.SaveChangesAsync(cancellationToken);
        await _mediator.Send(new CalculateComissaoRequest(pedido.Id), cancellationToken);

        return Unit.Value;
    }
}