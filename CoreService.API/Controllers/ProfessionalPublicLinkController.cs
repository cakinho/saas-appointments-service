using CoreService.Application.Queries.ProfessionalPublicLinks;
using CoreService.Application.Requests;
using CoreService.API.Attributes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessionalPublicLinkController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProfessionalPublicLinkController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPost("criar/{userId}")]
    public async Task<IActionResult> Criar(string userId, [FromBody] CreateProfessionalPublicLinkRequest request)
    {
        request.UserId = userId;
        var result = await _mediator.Send(request);
        return CreatedAtAction(nameof(Criar), new { id = result }, result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPut("atualizar/{userId}")]
    public async Task<IActionResult> Atualizar(string userId, [FromBody] UpdateProfessionalPublicLinkRequest request)
    {
        request.UserId = userId;
        await _mediator.Send(request);
        return NoContent();
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpGet("listar/{userId}")]
    public async Task<IActionResult> Listar(string userId, [FromQuery] string? businessId, [FromQuery] string? linkToken, [FromQuery] bool? isActive)
    {
        var query = new GetProfessionalPublicLinksQuery
        {
            UserId = userId,
            BusinessId = businessId,
            LinkToken = linkToken,
            IsActive = isActive
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpDelete("deletar/{userId}/{id}")]
    public async Task<IActionResult> Deletar(string userId, string id)
    {
        var request = new DeleteProfessionalPublicLinkRequest
        {
            Id = id,
            UserId = userId
        };
        await _mediator.Send(request);
        return NoContent();
    }
}