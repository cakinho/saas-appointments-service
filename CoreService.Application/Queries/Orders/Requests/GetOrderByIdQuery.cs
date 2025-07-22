using CoreService.Application.Queries.Orders.Dtos;
using MediatR;

namespace CoreService.Application.Queries.Orders.Requests;

public class GetOrderByIdQuery : IRequest<OrderDetailsDto>
{
    public string PedidoId { get; set; }

    public GetOrderByIdQuery(string pedidoId)
    {
        PedidoId = pedidoId;
    }
}