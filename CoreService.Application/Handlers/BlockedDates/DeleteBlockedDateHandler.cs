using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.BlockedDates;

public class DeleteBlockedDateHandler : IRequestHandler<DeleteBlockedDateRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;
    private readonly IAvailabilityCacheService _cacheService;

    public DeleteBlockedDateHandler(IApplicationDbContext context, IUserContextService userContextService, IAvailabilityCacheService cacheService)
    {
        _context = context;
        _userContextService = userContextService;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(DeleteBlockedDateRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var blockedDate = await _context.BlockedDates
            .FirstOrDefaultAsync(bd => bd.Id == request.Id && bd.UserId == request.UserId && bd.BusinessId == businessId, cancellationToken);

        if (blockedDate == null)
            throw new ArgumentException("Data bloqueada não encontrada ou não pertence ao usuário.");

        // Store date range for cache invalidation before deletion
        var startDate = blockedDate.StartDate;
        var endDate = blockedDate.EndDate;
        var userId = blockedDate.UserId;

        _context.BlockedDates.Remove(blockedDate);
        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate cache for the deleted date range
        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            await _cacheService.InvalidateBlockedDatesAsync(userId, date);
        }
        
        return Unit.Value;
    }
}