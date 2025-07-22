using CoreService.Domain.Entities;

namespace CoreService.Domain.Interfaces.Queries.Commission;

public interface ICommissionQueryRepository
{
    IQueryable<Entities.Commission> BuscarTodasComissoesAsync(CancellationToken cancellationToken);
    IQueryable<Entities.Commission> BuscarComissoesDoBarbeiroAsync(string barbeiroId, CancellationToken cancellationToken);
}