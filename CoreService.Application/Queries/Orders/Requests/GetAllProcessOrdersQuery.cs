using CoreService.Application.Queries.Orders.Dtos;
using CoreService.CrossCutting.Paginations;
using MediatR;

namespace CoreService.Application.Queries.Orders.Requests;

public record GetAllProcessOrdersQuery(PaginationFilter Pagination) : IRequest<PaginatedResult<OrderResponse>>;