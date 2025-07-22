using CoreService.API.Attributes;
using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Commission.Requests;
using CoreService.Application.Requests;
using CoreService.CrossCutting.Paginations;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommissionController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUserAccessor _userAccessor;
    private readonly IApplicationDbContext _context;

    public CommissionController(IUserAccessor userAccessor, IApplicationDbContext context, IMediator mediator)
    {
        _userAccessor = userAccessor;
        _context = context;
        _mediator = mediator;
    }

    [AuthorizeRole(UserRules.AdminUser)]
    [HttpPost]
    public async Task<IActionResult> CreateCommission([FromBody] CreateCommissionRequest request, CancellationToken cancellationToken)
    {
        var barbeiroId = _userAccessor.GetUserId();

        // desativar comissões antigas
        var comissoesAntigas = await _context.Set<CommissionRule>()
            .Where(c => c.UserId == barbeiroId && c.Type == request.Regra && c.Status == CommissionRuleStatus.Active)
            .ToListAsync();

        foreach (var comissao in comissoesAntigas)
            comissao.Status = CommissionRuleStatus.Inactive;

        var nova = new CommissionRule
        {
            Id = Guid.NewGuid().ToString(),
            UserId = barbeiroId,
            Type = request.Regra,
            Percentual = request.Percentual,
            Status = CommissionRuleStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _context.AddAsync(nova, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Comissão registrada com sucesso");
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet]
    public async Task<IActionResult> GetAllCommissions([FromQuery] PaginationFilter pagination)
    {
        var resultado = await _mediator.Send(new GetComissionsQuery(pagination));
        return Ok(resultado);
    }

    [AuthorizeRole(UserRules.AdminUser, UserRules.User)]
    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetCommissionDetailsByPedidoFinalizado(string id)
    {
        var resultado = await _mediator.Send(new GetComissionDetailsQuery(id));
        return Ok(resultado);
    }
}