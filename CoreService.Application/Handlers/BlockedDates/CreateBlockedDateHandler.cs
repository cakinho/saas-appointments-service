using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.BlockedDates;

public class CreateBlockedDateHandler : IRequestHandler<CreateBlockedDateRequest, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;
    private readonly IAvailabilityCacheService _cacheService;

    public CreateBlockedDateHandler(IApplicationDbContext context, IUserContextService userContextService, IAvailabilityCacheService cacheService)
    {
        _context = context;
        _userContextService = userContextService;
        _cacheService = cacheService;
    }

    public async Task<string> Handle(CreateBlockedDateRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        // Validar e converter datas
        var (startDate, endDate) = ValidateAndParseDates(request.StartDate, request.EndDate);
        
        // Validar se não são datas passadas
        ValidatePastDates(startDate);
        
        // Validar sobreposição com períodos existentes
        await ValidateOverlappingPeriods(request.UserId, businessId, startDate, endDate, cancellationToken);

        var blockedDate = new BlockedDate(
            request.UserId,
            startDate,
            endDate,
            businessId,
            request.Reason
        );

        blockedDate.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.AddAsync(blockedDate, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate cache for all dates in the blocked period
        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            await _cacheService.InvalidateBlockedDatesAsync(request.UserId, date);
        }

        return blockedDate.Id;
    }

    private static (DateTime startDate, DateTime endDate) ValidateAndParseDates(string startDateStr, string endDateStr)
    {
        if (!DateTime.TryParse(startDateStr, out var startDate))
            throw new ArgumentException($"Formato de data inválido para StartDate: {startDateStr}. Use o formato yyyy-MM-dd");

        if (!DateTime.TryParse(endDateStr, out var endDate))
            throw new ArgumentException($"Formato de data inválido para EndDate: {endDateStr}. Use o formato yyyy-MM-dd");

        if (startDate > endDate)
            throw new ArgumentException("Data de início deve ser menor ou igual à data de fim.");

        return (startDate.Date, endDate.Date);
    }

    private static void ValidatePastDates(DateTime startDate)
    {
        // Usar DateTime.Now.Date em vez de UtcNow para considerar o fuso horário local
        var today = DateTime.Now.Date;
        if (startDate < today)
            throw new ArgumentException($"Não é possível bloquear datas que já passaram. Data informada: {startDate:yyyy-MM-dd}, Data atual: {today:yyyy-MM-dd}");
    }

    private async Task ValidateOverlappingPeriods(string userId, string businessId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var hasOverlap = await _context.BlockedDates
            .AnyAsync(bd => bd.UserId == userId 
                         && bd.BusinessId == businessId
                         && bd.StartDate <= endDate 
                         && bd.EndDate >= startDate, 
                      cancellationToken);

        if (hasOverlap)
            throw new ArgumentException("Já existe um período bloqueado que sobrepõe com as datas informadas.");
    }
}