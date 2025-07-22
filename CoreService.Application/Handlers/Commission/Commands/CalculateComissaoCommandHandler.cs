using CoreService.Application.Queries.Commission.DTOS;
using CoreService.Application.Requests;
using CoreService.Domain.Interfaces;
using MediatR;
using ICommissionService = CoreService.Application.Interfaces.Commission.ICommissionService;

namespace CoreService.Application.Handlers.Commission.Commands;

public class CalculateComissaoCommandHandler : IRequestHandler<CalculateComissaoRequest, CommissionsDto>
{
    private readonly IOrderRepository _orderRepo;
    private readonly ICommissionService _comissaoService;

    public CalculateComissaoCommandHandler(IOrderRepository orderRepo, ICommissionService comissaoService)
    {
        _orderRepo = orderRepo;
        _comissaoService = comissaoService;
    }

    public async Task<CommissionsDto> Handle(CalculateComissaoRequest request, CancellationToken cancellationToken)
    {
        var pedido = await _orderRepo.ObterPedidoComItensAsync(request.PedidoId, cancellationToken);

        if (pedido == null)
            return new CommissionsDto();

        var comissao = await _comissaoService.CalcularERegistrarComissaoAsync(pedido, cancellationToken);

       return new CommissionsDto
        {
            Id = comissao.Id,
            BarberId = comissao.UserId,
            OrderId = comissao.OrderId,
            TotalValue = comissao.TotalValue,
            CreatedAt = comissao.CreatedAt
        };
    }
}
