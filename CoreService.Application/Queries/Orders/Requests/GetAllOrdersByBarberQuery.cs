using CoreService.Application.Queries.Orders.Dtos;
using MediatR;

namespace CoreService.Application.Queries.Orders.Requests;

public class GetAllOrdersByBarberQuery : IRequest<List<OrderResponse>>
{
}