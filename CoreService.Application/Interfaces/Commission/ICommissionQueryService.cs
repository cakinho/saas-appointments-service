using CoreService.Domain.Entities;

namespace CoreService.Application.Interfaces.Commission;

public interface ICommissionQueryService
{
    IQueryable<Domain.Entities.Commission> GetAllCommissions(CancellationToken cancellationToken);
    IQueryable<Domain.Entities.Commission> GetAllCommissionsByBarber(string barbeiroId, CancellationToken cancellationToken);
}