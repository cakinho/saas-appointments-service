using CoreService.Application.Queries.BlockedDates;
using CoreService.Application.Requests;
using CoreService.API.Attributes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlockedDateController : ControllerBase
{
    private readonly IMediator _mediator;

    public BlockedDateController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPost("criar/{userId}")]
    public async Task<IActionResult> Criar(string userId, [FromBody] CreateBlockedDateRequest request)
    {
        request.UserId = userId;
        var result = await _mediator.Send(request);
        return CreatedAtAction(nameof(Criar), new { id = result }, result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPut("atualizar/{userId}/{id}")]
    public async Task<IActionResult> Atualizar(string userId, string id, [FromBody] UpdateBlockedDateRequest request)
    {
        request.UserId = userId;
        request.Id = id;
        await _mediator.Send(request);
        return NoContent();
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpGet("listar/{userId}")]
    public async Task<IActionResult> Listar(string userId, [FromQuery] GetBlockedDatesQuery query)
    {
        query.UserId = userId;
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpDelete("deletar/{userId}/{id}")]
    public async Task<IActionResult> Deletar(string userId, string id)
    {
        var request = new DeleteBlockedDateRequest
        {
            Id = id,
            UserId = userId
        };
        await _mediator.Send(request);
        return NoContent();
    }
}