using CoreService.Application.Common.Interfaces;
using CoreService.Application.DTOs;
using CoreService.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Services;

/// <summary>
/// Representa um intervalo de tempo contínuo para otimização
/// </summary>
internal class TimeInterval
{
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }

    public TimeInterval(TimeOnly start, TimeOnly end)
    {
        Start = start;
        End = end;
    }

    public int DurationMinutes => (int)(End - Start).TotalMinutes;

    public bool OverlapsWith(TimeInterval other)
    {
        return Start < other.End && End > other.Start;
    }
}

public class TimeSlotGeneratorService : ITimeSlotGeneratorService
{
    private readonly IApplicationDbContext _context;

    public TimeSlotGeneratorService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TimeSlot>> GenerateAvailableSlotsAsync(
        string userId, 
        DateTime date, 
        int durationMinutes, 
        int? bufferMinutes, 
        CancellationToken cancellationToken = default)
    {
        // Use 0 as default if bufferMinutes is null
        var actualBufferMinutes = bufferMinutes ?? 0;
        
        // Get day of week (0=Sunday, 6=Saturday)
        var dayOfWeek = (int)date.DayOfWeek;

        // Get availability rules for the user and day of week
        var availabilityRule = await GetAvailabilityRuleAsync(userId, dayOfWeek, cancellationToken);
        if (availabilityRule == null)
        {
            return new List<TimeSlot>();
        }

        // Check if date is blocked
        var isDateBlocked = await IsDateBlockedAsync(userId, date, cancellationToken);
        if (isDateBlocked)
        {
            return new List<TimeSlot>();
        }

        // LÓGICA PRINCIPAL: Calcular horário efetivo de início
        var agora = DateTime.Now;
        var horarioMinimo = agora.AddHours(availabilityRule.MinimumNoticeHours);
        
        // Combinar data solicitada com horários de disponibilidade
        var inicioDisponibilidade = date.Date.Add(availabilityRule.StartTime.ToTimeSpan());
        var fimDisponibilidade = date.Date.Add(availabilityRule.EndTime.ToTimeSpan());
        
        // REGRA PRINCIPAL: Usar sempre o MAIOR entre horário mínimo e início da disponibilidade
        var horarioEfetivoInicio = horarioMinimo > inicioDisponibilidade ? horarioMinimo : inicioDisponibilidade;
        
        // Se o horário efetivo já passou do fim da disponibilidade, não há slots
        if (horarioEfetivoInicio >= fimDisponibilidade)
        {
            return new List<TimeSlot>();
        }
        
        // Converter para TimeOnly para trabalhar com intervalos
        var inicioEfetivoTimeOnly = TimeOnly.FromDateTime(horarioEfetivoInicio);
        
        // NOVA ESTRATÉGIA OTIMIZADA: Trabalhar com intervalos de tempo livre
        
        // 1. Pega o horário de funcionamento ajustado como intervalo base
        var workingInterval = new TimeInterval(inicioEfetivoTimeOnly, availabilityRule.EndTime);
        var freeIntervals = new List<TimeInterval> { workingInterval };

        // 2. Subtrai os intervalos de pausas/breaks
        freeIntervals = SubtractBreakIntervals(freeIntervals, availabilityRule.AvailabilityBreaks);

        // 3. Subtrai os intervalos ocupados (agendamentos existentes)
        var occupiedSlots = await GetOccupiedSlotsAsync(userId, date, cancellationToken);
        freeIntervals = SubtractOccupiedIntervals(freeIntervals, occupiedSlots);

        // 4. Aplica as regras de buffer nos intervalos resultantes
        var totalMinutes = durationMinutes + actualBufferMinutes;
        freeIntervals = FilterIntervalsByMinimumDuration(freeIntervals, totalMinutes);

        // 5. SÓ DEPOIS converte os intervalos livres em slots individuais
        var finalSlots = ConvertIntervalsToSlots(freeIntervals, durationMinutes, actualBufferMinutes);

        return finalSlots;
    }

    private async Task<Domain.Entities.ProfessionalAvailabilityRule?> GetAvailabilityRuleAsync(
        string userId, 
        int dayOfWeek, 
        CancellationToken cancellationToken)
    {
        return await _context.ProfessionalAvailabilityRules
            .Include(r => r.AvailabilityBreaks)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.DayOfWeek == dayOfWeek, cancellationToken);
    }

    private async Task<bool> IsDateBlockedAsync(string userId, DateTime date, CancellationToken cancellationToken)
    {
        return await _context.BlockedDates
            .AnyAsync(bd => bd.UserId == userId && 
                           bd.StartDate.Date <= date.Date && 
                           bd.EndDate.Date >= date.Date, cancellationToken);
    }

    private async Task<List<OccupiedSlot>> GetOccupiedSlotsAsync(
        string userId, 
        DateTime date, 
        CancellationToken cancellationToken)
    {
        var blockingStatuses = new[] { "agendado", "confirmado", "reagendado", "aguardando_resposta_humana" };

        var appointments = await _context.Appointments
            .Where(a => a.User == userId && 
                       a.DateTime.Date == date.Date &&
                       blockingStatuses.Contains(a.Status))
            .ToListAsync(cancellationToken);

        return appointments.Select(a => new OccupiedSlot
        {
            StartTime = TimeOnly.FromDateTime(a.DateTime.DateTime),
            EndTime = a.EndTime.HasValue 
                ? TimeOnly.FromDateTime(a.EndTime.Value.DateTime)
                : TimeOnly.FromDateTime(a.DateTime.DateTime).AddMinutes(30) // Default 30 minutes if no end time
        }).ToList();
    }

    /// <summary>
    /// Subtrai intervalos de pausas dos intervalos livres
    /// </summary>
    private List<TimeInterval> SubtractBreakIntervals(
        List<TimeInterval> freeIntervals, 
        List<Domain.Entities.AvailabilityBreak> breaks)
    {
        var result = new List<TimeInterval>();

        foreach (var interval in freeIntervals)
        {
            var currentIntervals = new List<TimeInterval> { interval };

            foreach (var breakTime in breaks)
            {
                var breakInterval = new TimeInterval(breakTime.BreakStartTime, breakTime.BreakEndTime);
                currentIntervals = SubtractSingleInterval(currentIntervals, breakInterval);
            }

            result.AddRange(currentIntervals);
        }

        return result;
    }

    /// <summary>
    /// Subtrai intervalos ocupados (agendamentos) dos intervalos livres
    /// </summary>
    private List<TimeInterval> SubtractOccupiedIntervals(
        List<TimeInterval> freeIntervals, 
        List<OccupiedSlot> occupiedSlots)
    {
        var result = new List<TimeInterval>();

        foreach (var interval in freeIntervals)
        {
            var currentIntervals = new List<TimeInterval> { interval };

            foreach (var occupied in occupiedSlots)
            {
                var occupiedInterval = new TimeInterval(occupied.StartTime, occupied.EndTime);
                currentIntervals = SubtractSingleInterval(currentIntervals, occupiedInterval);
            }

            result.AddRange(currentIntervals);
        }

        return result;
    }

    /// <summary>
    /// Subtrai um único intervalo de uma lista de intervalos
    /// </summary>
    private List<TimeInterval> SubtractSingleInterval(
        List<TimeInterval> intervals, 
        TimeInterval toSubtract)
    {
        var result = new List<TimeInterval>();

        foreach (var interval in intervals)
        {
            if (!interval.OverlapsWith(toSubtract))
            {
                // Não há sobreposição, mantém o intervalo original
                result.Add(interval);
            }
            else
            {
                // Há sobreposição, precisa dividir o intervalo
                
                // Parte antes da sobreposição
                if (interval.Start < toSubtract.Start)
                {
                    result.Add(new TimeInterval(interval.Start, toSubtract.Start));
                }

                // Parte depois da sobreposição
                if (interval.End > toSubtract.End)
                {
                    result.Add(new TimeInterval(toSubtract.End, interval.End));
                }
            }
        }

        return result;
    }

    /// <summary>
    /// Filtra intervalos que têm pelo menos a duração mínima necessária
    /// </summary>
    private List<TimeInterval> FilterIntervalsByMinimumDuration(
        List<TimeInterval> intervals, 
        int minimumMinutes)
    {
        return intervals.Where(interval => interval.DurationMinutes >= minimumMinutes).ToList();
    }

    /// <summary>
    /// Converte intervalos livres em slots individuais
    /// </summary>
    private List<TimeSlot> ConvertIntervalsToSlots(
        List<TimeInterval> freeIntervals, 
        int durationMinutes, 
        int bufferMinutes)
    {
        var finalSlots = new List<TimeSlot>();
        var totalMinutes = durationMinutes + bufferMinutes;
        
        // Define o incremento baseado no buffer:
        // - Se bufferMinutes > 0, usa exatamente o valor do buffer como incremento
        // - Se bufferMinutes = 0, usa a duração completa (sem sobreposição)
        var incrementMinutes = bufferMinutes > 0 ? bufferMinutes : durationMinutes;

        foreach (var interval in freeIntervals)
        {
            var current = interval.Start;
            
            while (current.AddMinutes(totalMinutes) <= interval.End)
            {
                var slotEnd = current.AddMinutes(durationMinutes);
                
                finalSlots.Add(new TimeSlot
                {
                    StartTime = current.ToString("HH:mm"),
                    EndTime = slotEnd.ToString("HH:mm")
                });

                current = current.AddMinutes(incrementMinutes);
            }
        }

        return finalSlots.OrderBy(s => s.StartTime).ToList();
    }
}