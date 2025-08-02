using CoreService.Application.Queries.Appointments;
using CoreService.Application.Requests;
using CoreService.API.Attributes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPost("criar")]
    public async Task<IActionResult> Criar([FromBody] CreateAppointmentRequest request)
    {
        var result = await _mediator.Send(request);
        return CreatedAtAction(nameof(Criar), new { id = result }, result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpPut("atualizar/{id}")]
    public async Task<IActionResult> Atualizar(string id, [FromBody] UpdateAppointmentRequest request)
    {
        request.Id = id;
        await _mediator.Send(request);
        return NoContent();
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpGet("listar")]
    public async Task<IActionResult> Listar([FromQuery] string? id, [FromQuery] string? clientName, 
        [FromQuery] string? status, [FromQuery] DateTimeOffset? startDate, [FromQuery] DateTimeOffset? endDate,
        [FromQuery] string? user, [FromQuery] string? serviceId)
    {
        var query = new GetAppointmentsQuery
        {
            Id = id,
            ClientName = clientName,
            Status = status,
            StartDate = startDate,
            EndDate = endDate,
            User = user,
            ServiceId = serviceId
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [AuthorizeRole("AdminUser", "User")]
    [HttpDelete("deletar/{id}")]
    public async Task<IActionResult> Deletar(string id)
    {
        var request = new DeleteAppointmentRequest
        {
            Id = id
        };
        await _mediator.Send(request);
        return NoContent();
    }
}