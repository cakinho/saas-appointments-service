using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces.Commission;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Services;

public class CommissionService : ICommissionService
{
    private readonly IApplicationDbContext _context;

    public CommissionService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Commission> CalcularERegistrarComissaoAsync(Order? order, CancellationToken cancellationToken)
    {
        var catalogItems = await _context.Catalogs
            .Where(c => order!.OrderItems.Select(i => i.CatalogId).Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var rules = await _context.CommissionRules
            .Where(r => r.UserId == order!.BarberId && r.Status == CommissionRuleStatus.Active)
            .ToListAsync(cancellationToken);

        decimal totalCommission = 0;

        foreach (var item in order.OrderItems)
        {
            if (!catalogItems.TryGetValue(item.CatalogId, out var catalogo))
                continue;

            var tipo = catalogo.Type == CatalogTypeEnum.Product
                ? CommissionRuleType.Product
                : CommissionRuleType.Service;

            var rule = rules.FirstOrDefault(r => r.Type == tipo);
            if (rule == null) continue;

            var valorComissao = item.TotalValue * (rule.Percentual / 100);
            item.CommissionValue = valorComissao;
            totalCommission += valorComissao;
        }

        order.TotalCommission = totalCommission;

        var commission = new Commission
        {
            UserId = order.BarberId,
            OrderId = order.Id,
            TotalValue = totalCommission
        };

        _context.Commissions.Add(commission);

        await _context.SaveChangesAsync(cancellationToken);
        return commission;
    }
}