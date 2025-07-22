using CoreService.API.Attributes;
using CoreService.Application.Queries.Client;
using CoreService.Application.Requests;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CreateClienteRequest request)
    {
        var id = await _mediator.Send(request);
        return CreatedAtAction(nameof(ObterPorId), new { id }, id);
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(string id)
    {
        var cliente = await _mediator.Send(new GetClientByIdQuery(id));
        return Ok(cliente);
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet]
    public async Task<IActionResult> BuscarClientes([FromQuery] string busca)
    {
        var resultado = await _mediator.Send(new GetClientsByFilterQuery(busca));
        return Ok(resultado);
    }
}