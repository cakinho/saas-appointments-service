using CoreService.API.Attributes;
using CoreService.Application.Queries.Client;
using CoreService.Application.Requests;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserBarberController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserBarberController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AuthorizeRole(UserRules.AdminUser)]
    [HttpPost("cadaster")]
    public async Task<IActionResult> CreateBarber([FromBody] CreateBarberRequest request)
    {
        var id = await _mediator.Send(request);
        return CreatedAtAction(nameof(CreateBarber), new { id }, id);
    }

    [AuthorizeRole(UserRules.AdminUser)]
    [HttpPost("{barberId}/commission")]
    public async Task<IActionResult> CadastrarComissao(string barberId, [FromBody] CreateCommissionRequest request)
    {
        request.BarbeiroId = barberId;
        await _mediator.Send(request);
        return NoContent();
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] bool? isActive, [FromQuery] string? name)
    {
        // Validação de multi-tenancy - BusinessId sempre vem do token, não do parâmetro
        var query = new GetUserBarberListQuery
        {
            IsActive = isActive,
            Name = name
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateBarberRequest command)
    {
        if (id != command.Id)
            return BadRequest("ID da URL difere do corpo da requisição.");

        await _mediator.Send(command);
        return NoContent();
    }
}