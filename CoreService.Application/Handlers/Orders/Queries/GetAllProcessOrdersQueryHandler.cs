using CoreService.Application.Interfaces.Pedido;
using CoreService.Application.Queries.Orders.Dtos;
using CoreService.Application.Queries.Orders.Requests;
using CoreService.CrossCutting.Paginations;
using CoreService.CrossCutting.Services;
using MediatR;

namespace CoreService.Application.Handlers.Pedidos.Queries;

public class GetAllProcessOrdersQueryHandler : IRequestHandler<GetAllProcessOrdersQuery, PaginatedResult<OrderResponse>>
{
    private readonly IPaginationService _paginationService;
    private readonly IOrderQueryService _orderService;

    public GetAllProcessOrdersQueryHandler(IPaginationService paginationService, IOrderQueryService orderService)
    {
        _paginationService = paginationService;
        _orderService = orderService;
    }

    public async Task<PaginatedResult<OrderResponse>> Handle(GetAllProcessOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = _orderService.BuscarTodosPedidosEmAndamentoAsync(cancellationToken);

        var query = orders
            .AsQueryable()
            .Select(p => new OrderResponse
            {
                Id = p.Id,
                Data = p.CreatedAt,
                Status = p.Status.ToString(),
                ValorTotal = p.TotalValue,
                ClienteNome = p.Client.Name
            });

        return await _paginationService.PaginateAsync(query, request.Pagination, cancellationToken);
    }
}