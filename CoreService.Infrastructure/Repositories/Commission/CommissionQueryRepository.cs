using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using CoreService.Domain.Interfaces.Queries.Commission;
using CoreService.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Infrastructure.Repositories.Commission;

public class CommissionQueryRepository : ICommissionQueryRepository
{
    private readonly AppDbContext _context;

    public CommissionQueryRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<Domain.Entities.Commission> BuscarTodasComissoesAsync(CancellationToken cancellationToken)
    {
        return _context.Commissions
            .Include(c => c.Order)
            .Where(c => c.Order.Status == OrderStatusEnum.Finalizado)
            .OrderByDescending(c => c.CreatedAt);
    }

    public IQueryable<Domain.Entities.Commission> BuscarComissoesDoBarbeiroAsync(string barbeiroId, CancellationToken cancellationToken)
    {
        return _context.Commissions
            .Include(c => c.Order)
            .Where(c => c.Order.Status == OrderStatusEnum.Finalizado && c.UserId == barbeiroId)
            .OrderByDescending(c => c.CreatedAt);
    }
}