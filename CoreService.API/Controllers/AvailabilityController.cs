using CoreService.API.Attributes;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.API.Controllers;

/// <summary>
/// Controller para cálculo de disponibilidade de profissionais
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AvailabilityController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAvailabilityCacheService _cacheService;

    public AvailabilityController(IMediator mediator, IAvailabilityCacheService cacheService)
    {
        _mediator = mediator;
        _cacheService = cacheService;
    }

    /// <summary>
    /// Calcula a disponibilidade de um profissional para um serviço específico em uma data
    /// </summary>
    /// <param name="request">Dados para cálculo de disponibilidade</param>
    /// <returns>Lista de horários disponíveis</returns>
    /// <response code="200">Disponibilidade calculada com sucesso</response>
    /// <response code="400">Parâmetros inválidos</response>
    /// <response code="401">Token JWT inválido ou ausente</response>
    /// <response code="403">Usuário não tem permissão para acessar este recurso</response>
    /// <response code="404">Usuário ou serviço não encontrado</response>
    /// <response code="422">Regras de negócio violadas</response>
    [AuthorizeRole("AdminUser", "User")]
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(AvailabilityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate([FromBody] CalculateAvailabilityRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    /// <summary>
    /// Valida se um slot específico está disponível para agendamento
    /// </summary>
    /// <param name="request">Dados do slot a ser validado</param>
    /// <returns>Resultado da validação do slot</returns>
    /// <response code="200">Validação realizada com sucesso</response>
    /// <response code="400">Parâmetros inválidos</response>
    /// <response code="401">Token JWT inválido ou ausente</response>
    /// <response code="403">Usuário não tem permissão para acessar este recurso</response>
    /// <response code="404">Usuário ou serviço não encontrado</response>
    /// <response code="422">Regras de negócio violadas</response>
    [AuthorizeRole("AdminUser", "User")]
    [HttpPost("validate-slot")]
    [ProducesResponseType(typeof(SlotValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ValidateSlot([FromBody] ValidateSlotRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }


}