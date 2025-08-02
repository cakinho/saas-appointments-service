using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;

namespace CoreService.Application.Handlers.ProfessionalAvailabilityRules;

public class CreateProfessionalAvailabilityRuleHandler : IRequestHandler<CreateProfessionalAvailabilityRuleRequest, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;
    private readonly IAvailabilityCacheService _cacheService;

    public CreateProfessionalAvailabilityRuleHandler(IApplicationDbContext context, IUserContextService userContextService, IAvailabilityCacheService cacheService)
    {
        _context = context;
        _userContextService = userContextService;
        _cacheService = cacheService;
    }

    public async Task<string> Handle(CreateProfessionalAvailabilityRuleRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        // Converter strings para TimeOnly
        if (!TimeOnly.TryParse(request.StartTime, out var startTime))
            throw new ArgumentException($"Formato de horário inválido para StartTime: {request.StartTime}. Use o formato HH:mm");

        if (!TimeOnly.TryParse(request.EndTime, out var endTime))
            throw new ArgumentException($"Formato de horário inválido para EndTime: {request.EndTime}. Use o formato HH:mm");

        if (startTime >= endTime)
            throw new ArgumentException($"Horário de início ({startTime:HH:mm}) deve ser menor que o horário de fim ({endTime:HH:mm}). Verifique os valores enviados.");

        if (request.DayOfWeek < 0 || request.DayOfWeek > 6)
            throw new ArgumentException("Dia da semana deve estar entre 0 e 6.");

        if (request.MinimumNoticeHours < 0)
            throw new ArgumentException("Horas mínimas de antecedência deve ser maior ou igual a 0.");

        var availabilityRule = new ProfessionalAvailabilityRule
        {
            UserId = request.UserId,
            DayOfWeek = request.DayOfWeek,
            StartTime = startTime,
            EndTime = endTime,
            Timezone = request.Timezone,
            MinimumNoticeHours = request.MinimumNoticeHours,
            BusinessId = businessId,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _context.ProfessionalAvailabilityRules.AddAsync(availabilityRule, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Processar breaks se existirem
        if (request.Breaks != null && request.Breaks.Any())
        {
            foreach (var breakDto in request.Breaks)
            {
                // Só validar se os campos não estiverem vazios
                if (string.IsNullOrEmpty(breakDto.BreakStartTime) || string.IsNullOrEmpty(breakDto.BreakEndTime))
                {
                    continue; // Pular breaks com campos vazios
                }

                // Converter strings para TimeOnly
                if (!TimeOnly.TryParse(breakDto.BreakStartTime, out var breakStartTime))
                    throw new ArgumentException($"Formato de horário inválido para BreakStartTime: {breakDto.BreakStartTime}. Use o formato HH:mm");

                if (!TimeOnly.TryParse(breakDto.BreakEndTime, out var breakEndTime))
                    throw new ArgumentException($"Formato de horário inválido para BreakEndTime: {breakDto.BreakEndTime}. Use o formato HH:mm");

                if (breakStartTime >= breakEndTime)
                    throw new ArgumentException("Horário de início do break deve ser menor que o horário de fim do break.");

                // Validar se o break está dentro do horário de trabalho
                if (breakStartTime < startTime || breakEndTime > endTime)
                    throw new ArgumentException("Break deve estar dentro do horário de trabalho.");

                var availabilityBreak = new AvailabilityBreak
                {
                    AvailabilityRuleId = availabilityRule.Id,
                    BreakStartTime = breakStartTime,
                    BreakEndTime = breakEndTime,
                    BusinessId = businessId,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                await _context.AvailabilityBreaks.AddAsync(availabilityBreak, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        // Invalidate availability rules cache for the user
        await _cacheService.InvalidateAvailabilityRulesAsync(request.UserId);

        return availabilityRule.Id;
    }
}