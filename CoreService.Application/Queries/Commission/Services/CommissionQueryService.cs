using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces.Commission;
using CoreService.Domain.Entities;
using CoreService.Domain.Interfaces.Queries.Commission;

namespace CoreService.Application.Queries.Commission.Services;

public class CommissionQueryService : ICommissionQueryService
{
    private readonly ICommissionQueryRepository _commissionQueryRepository;
    private readonly IApplicationDbContext _appContext;

    public CommissionQueryService(ICommissionQueryRepository commissionQueryRepository, IApplicationDbContext appContext)
    {
        _commissionQueryRepository = commissionQueryRepository;
        _appContext = appContext;
    }

    public IQueryable<Domain.Entities.Commission> GetAllCommissions(CancellationToken cancellationToken)
    {
        return _commissionQueryRepository.BuscarTodasComissoesAsync(cancellationToken);

        
    }

    public IQueryable<Domain.Entities.Commission> GetAllCommissionsByBarber(string barbeiroId, CancellationToken cancellationToken)
    {
        return _commissionQueryRepository.BuscarComissoesDoBarbeiroAsync(barbeiroId, cancellationToken);
    }
}