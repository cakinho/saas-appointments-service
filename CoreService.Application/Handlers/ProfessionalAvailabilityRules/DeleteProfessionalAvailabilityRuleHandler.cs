using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalAvailabilityRules;

public class DeleteProfessionalAvailabilityRuleHandler : IRequestHandler<DeleteProfessionalAvailabilityRuleRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;
    private readonly IAvailabilityCacheService _cacheService;

    public DeleteProfessionalAvailabilityRuleHandler(IApplicationDbContext context, IUserContextService userContextService, IAvailabilityCacheService cacheService)
    {
        _context = context;
        _userContextService = userContextService;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(DeleteProfessionalAvailabilityRuleRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var availabilityRule = await _context.ProfessionalAvailabilityRules
            .FirstOrDefaultAsync(par => par.Id == request.Id && par.UserId == request.UserId && par.BusinessId == businessId, cancellationToken);

        if (availabilityRule == null)
            throw new ArgumentException("Regra de disponibilidade não encontrada ou não pertence ao usuário.");

        _context.ProfessionalAvailabilityRules.Remove(availabilityRule);
        await _context.SaveChangesAsync(cancellationToken);
        
        // Invalidate availability rules cache for the user
        await _cacheService.InvalidateAvailabilityRulesAsync(request.UserId);
        
        return Unit.Value;
    }
}