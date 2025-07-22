using CoreService.Application.Queries.Orders.Requests;
using MediatR;
using ICommissionService = CoreService.Application.Interfaces.Commission.ICommissionService;

namespace CoreService.Application.Handlers.Orders;

public class GetOrdersWithCommissionHandler : IRequestHandler<GetOrdersWithCommissionQuery>
{
    private readonly ICommissionService _comissaoService;

    public GetOrdersWithCommissionHandler(ICommissionService comissaoService)
    {
        _comissaoService = comissaoService;
    }

    public async Task<Unit> Handle(GetOrdersWithCommissionQuery request, CancellationToken cancellationToken)
    {
        return Unit.Value;
    }
}