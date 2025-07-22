using CoreService.Domain.Entities;

namespace CoreService.Application.Interfaces.Commission;

public interface ICommissionService
{
    Task<Domain.Entities.Commission> CalcularERegistrarComissaoAsync(Domain.Entities.Order? order, CancellationToken cancellationToken);
}