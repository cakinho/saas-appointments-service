using CoreService.API.Attributes;
using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Orders.Requests;
using CoreService.Application.Requests;
using CoreService.CrossCutting.Paginations;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController(IMediator mediator, IUserAccessor userAccessor) : ControllerBase
{
    private readonly IUserAccessor _userAccessor = userAccessor;

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpPost("criar")]
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        var pedidoId = await mediator.Send(command);
        return CreatedAtAction(nameof(CreateOrder), new { id = pedidoId }, new { pedidoId });
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpPut("complete")]
    public async Task<IActionResult> Complete([FromBody] CompleteOrder request)
    {
        await mediator.Send(request);
        return NoContent();
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(string id)
    {
        var result = await mediator.Send(new GetOrderByIdQuery(id));
        return Ok(result);
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet("barbeiro")]
    public async Task<IActionResult> GetOrdersByBarber()
    {
        var pedidos = await mediator.Send(new GetOrdersByBarberRequest());
        return Ok(pedidos);
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet]
    public async Task<IActionResult> GetAllProcessOrders([FromQuery] PaginationFilter pagination)
    {
        var result = await mediator.Send(new GetAllProcessOrdersQuery(pagination));
        return Ok(result);
    }

    [HttpPut("{id}/itens")]
    public async Task<IActionResult> AtualizarItensEmLote(string id, [FromBody] UpdateOrderItemsRequest request)
    {
        if (request.OrderId == id)
        {
            await mediator.Send(request);
            return NoContent();
        }

        return BadRequest();
    }
}