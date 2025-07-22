using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Commission.Commands;

public class CreateComissaoHandler : IRequestHandler<CreateCommissionRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserAccessor _userAccessor;

    public CreateComissaoHandler(IApplicationDbContext context, IUserAccessor userAccessor)
    {
        _context = context;
        _userAccessor = userAccessor;
    }

    public async Task<Unit> Handle(CreateCommissionRequest request, CancellationToken cancellationToken)
    {
        var barbeiroId = request.BarbeiroId ?? _userAccessor.GetUserId();

        if (request.Percentual < 0 || request.Percentual > 100)
            throw new ArgumentException("O percentual da comissão deve estar entre 0% e 100%.");

        var comissaoAnterior = await _context.Set<CommissionRule>()
            .FirstOrDefaultAsync(c =>
                    c.UserId == barbeiroId &&
                    c.Type == request.Regra &&
                    c.Status == CommissionRuleStatus.Active,
                cancellationToken);

        if (comissaoAnterior != null)
        {
            comissaoAnterior.Status = CommissionRuleStatus.Inactive;
        }

        var novaComissao = new CommissionRule
        {
            UserId = barbeiroId,
            Type = request.Regra,
            Percentual = request.Percentual,
            Status = CommissionRuleStatus.Active
        };

        await _context.AddAsync(novaComissao, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
