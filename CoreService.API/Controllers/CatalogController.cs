using CoreService.API.Attributes;
using CoreService.Application.Queries.Client;
using CoreService.Application.Requests;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly IMediator _mediator;

    public CatalogController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AuthorizeRole(UserRules.AdminUser)]
    [HttpPost("criar")]
    public async Task<IActionResult> Criar([FromBody] CreateCatalogRequest request)
    {
        var id = await _mediator.Send(request);
        return CreatedAtAction(nameof(Criar), new { id }, id);
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] CatalogTypeEnum? type, [FromQuery] CatalogStatus? status)
    {
        // Validação de multi-tenancy - BusinessId sempre vem do token, não do parâmetro
        var query = new GetCatalogListQuery
        {
            Type = type,
            Status = status
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}