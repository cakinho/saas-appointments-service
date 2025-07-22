using CoreService.Application.Responses;
using MediatR;

namespace CoreService.Application.Requests;

public class GetOrdersByBarberRequest : IRequest<List<OrderByBarberResponse>>
{ }
