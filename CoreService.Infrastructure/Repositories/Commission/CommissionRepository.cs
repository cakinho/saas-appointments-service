using CoreService.Domain.Entities;
using CoreService.Domain.Interfaces;
using CoreService.Persistence.Context;

namespace CoreService.Infrastructure.Repositories.Commission;

public class CommissionRepository : ICommissionRepository
{
    private readonly AppDbContext _context;

    public CommissionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Domain.Entities.Commission commission, CancellationToken cancellationToken)
    {
        await _context.Commissions.AddAsync(commission, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Domain.Entities.Commission commission, CancellationToken cancellationToken)
    {
        _context.Commissions.Update(commission);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Domain.Entities.Commission?> ObterPorIdAsync(string id, CancellationToken cancellationToken)
    {
        return await _context.Commissions.FindAsync([id], cancellationToken);
    }
}