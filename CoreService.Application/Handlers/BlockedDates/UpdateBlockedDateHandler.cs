using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.BlockedDates;

public class UpdateBlockedDateHandler : IRequestHandler<UpdateBlockedDateRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;
    private readonly IAvailabilityCacheService _cacheService;

    public UpdateBlockedDateHandler(IApplicationDbContext context, IUserContextService userContextService, IAvailabilityCacheService cacheService)
    {
        _context = context;
        _userContextService = userContextService;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(UpdateBlockedDateRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        // Converter strings para DateTime
        if (!DateTime.TryParse(request.StartDate, out var startDate))
            throw new ArgumentException($"Formato de data inválido para StartDate: {request.StartDate}. Use o formato yyyy-MM-dd");

        if (!DateTime.TryParse(request.EndDate, out var endDate))
            throw new ArgumentException($"Formato de data inválido para EndDate: {request.EndDate}. Use o formato yyyy-MM-dd");

        if (startDate > endDate)
            throw new ArgumentException("Data de início deve ser menor ou igual à data de fim.");

        var blockedDate = await _context.BlockedDates
            .FirstOrDefaultAsync(bd => bd.Id == request.Id && bd.BusinessId == businessId, cancellationToken);

        if (blockedDate == null)
            throw new KeyNotFoundException("Data bloqueada não encontrada.");

        // Store old dates for cache invalidation
        var oldStartDate = blockedDate.StartDate;
        var oldEndDate = blockedDate.EndDate;

        blockedDate.StartDate = startDate;
        blockedDate.EndDate = endDate;
        blockedDate.Reason = request.Reason;
        blockedDate.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate cache for old date range
        for (var date = oldStartDate; date <= oldEndDate; date = date.AddDays(1))
        {
            await _cacheService.InvalidateBlockedDatesAsync(blockedDate.UserId, date);
        }

        // Invalidate cache for new date range (if different)
        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            await _cacheService.InvalidateBlockedDatesAsync(blockedDate.UserId, date);
        }
        
        return Unit.Value;
    }
}