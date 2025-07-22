using CoreService.Application.Queries.Orders.Dtos;
using MediatR;

namespace CoreService.Application.Queries.Orders.Requests;

public record GetOrdersWithCommissionQuery : IRequest<List<OrderResponse>>, IRequest<Unit>;
