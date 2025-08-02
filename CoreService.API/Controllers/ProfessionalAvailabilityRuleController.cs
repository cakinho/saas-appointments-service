using CoreService.Application.Queries.ProfessionalAvailabilityRules;
using CoreService.Application.Requests;
using CoreService.API.Attributes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessionalAvailabilityRuleController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProfessionalAvailabilityRuleController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPost("criar/{userId}")]
    public async Task<IActionResult> Criar(string userId, [FromBody] CreateProfessionalAvailabilityRuleRequest request)
    {
        request.UserId = userId;
        var result = await _mediator.Send(request);
        return CreatedAtAction(nameof(Criar), new { id = result }, result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPut("atualizar/{userId}/{id}")]
    public async Task<IActionResult> Atualizar(string userId, string id, [FromBody] UpdateProfessionalAvailabilityRuleRequest request)
    {
        request.UserId = userId;
        request.Id = id;
        await _mediator.Send(request);
        return NoContent();
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpGet("listar/{userId}")]
    public async Task<IActionResult> Listar(string userId, [FromQuery] string? businessId, [FromQuery] int? dayOfWeek)
    {
        var query = new GetProfessionalAvailabilityRulesQuery
        {
            UserId = userId,
            BusinessId = businessId,
            DayOfWeek = dayOfWeek
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpDelete("deletar/{userId}/{id}")]
    public async Task<IActionResult> Deletar(string userId, string id)
    {
        var request = new DeleteProfessionalAvailabilityRuleRequest
        {
            Id = id,
            UserId = userId
        };
        await _mediator.Send(request);
        return NoContent();
    }
}