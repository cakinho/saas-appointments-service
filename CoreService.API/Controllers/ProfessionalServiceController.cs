using CoreService.Application.Queries.ProfessionalServices;
using CoreService.Application.Requests;
using CoreService.API.Attributes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessionalServiceController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProfessionalServiceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPost("criar/{userId}")]
    public async Task<IActionResult> Criar(string userId, [FromBody] CreateProfessionalServiceRequest request)
    {
        request.UserId = userId;
        var result = await _mediator.Send(request);
        return CreatedAtAction(nameof(Criar), new { id = result }, result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPut("atualizar/{userId}")]
    public async Task<IActionResult> Atualizar(string userId, [FromBody] UpdateProfessionalServiceRequest request)
    {
        request.UserId = userId;
        await _mediator.Send(request);
        return NoContent();
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpGet("listar/{userId}")]
    public async Task<IActionResult> Listar(string userId, [FromQuery] string? serviceId, [FromQuery] string? businessId)
    {
        var query = new GetProfessionalServicesQuery
        {
            UserId = userId,
            ServiceId = serviceId,
            BusinessId = businessId
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpDelete("deletar/{userId}/{id}")]
    public async Task<IActionResult> Deletar(string userId, string id)
    {
        var request = new DeleteProfessionalServiceRequest
        {
            Id = id,
            UserId = userId
        };
        await _mediator.Send(request);
        return NoContent();
    }
}