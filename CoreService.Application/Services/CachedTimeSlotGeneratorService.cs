using CoreService.Application.Common.Interfaces;
using CoreService.Application.DTOs;
using CoreService.Application.Interfaces;
using CoreService.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Services;

/// <summary>
/// Representa um intervalo de tempo contínuo para otimização
/// </summary>
internal class CachedTimeInterval
{
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }

    public CachedTimeInterval(TimeOnly start, TimeOnly end)
    {
        Start = start;
        End = end;
    }

    public int DurationMinutes => (int)(End - Start).TotalMinutes;

    public bool OverlapsWith(CachedTimeInterval other)
    {
        return Start < other.End && End > other.Start;
    }
}

public class CachedTimeSlotGeneratorService : ICachedTimeSlotGeneratorService
{
    private readonly IApplicationDbContext _context;

    public CachedTimeSlotGeneratorService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TimeSlot>> GenerateAvailableSlotsAsync(
        AvailabilityData availabilityData,
        DateTime date, 
        int durationMinutes, 
        int? bufferMinutes, 
        CancellationToken cancellationToken = default)
    {
        // Use 0 as default if bufferMinutes is null
        var actualBufferMinutes = bufferMinutes ?? 0;

        // Check if we have availability rules from cache
        if (availabilityData.AvailabilityRule == null)
        {
            return new List<TimeSlot>();
        }

        // Check if date is blocked using cached blocked dates
        var isDateBlocked = IsDateBlockedFromCache(availabilityData.BlockedDates, date);
        if (isDateBlocked)
        {
            return new List<TimeSlot>();
        }

        // OPTIMIZED STRATEGY: Work with free time intervals
        
        // 1. Get working hours as base interval
        var workingInterval = new CachedTimeInterval(
            availabilityData.AvailabilityRule.StartTime, 
            availabilityData.AvailabilityRule.EndTime);
        var freeIntervals = new List<CachedTimeInterval> { workingInterval };

        // 2. Subtract break intervals
        freeIntervals = SubtractBreakIntervals(freeIntervals, availabilityData.AvailabilityRule.AvailabilityBreaks);

        // 3. Subtract occupied intervals (appointments - still need to fetch fresh from DB)
        var occupiedSlots = await GetOccupiedSlotsAsync(availabilityData.UserId, date, cancellationToken);
        freeIntervals = SubtractOccupiedIntervals(freeIntervals, occupiedSlots);

        // 4. Apply buffer rules to resulting intervals
        var totalMinutes = durationMinutes + actualBufferMinutes;
        freeIntervals = FilterIntervalsByMinimumDuration(freeIntervals, totalMinutes);

        // 5. ONLY THEN convert free intervals to individual slots
        var finalSlots = ConvertIntervalsToSlots(freeIntervals, durationMinutes, actualBufferMinutes);

        return finalSlots;
    }

    private bool IsDateBlockedFromCache(List<Domain.Entities.BlockedDate> blockedDates, DateTime date)
    {
        return blockedDates.Any(bd => 
            bd.StartDate.Date <= date.Date && 
            bd.EndDate.Date >= date.Date);
    }

    private async Task<List<OccupiedSlot>> GetOccupiedSlotsAsync(
        string userId, 
        DateTime date, 
        CancellationToken cancellationToken)
    {
        // Appointments are always fetched fresh from database (not cached)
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
    /// Subtract break intervals from free intervals
    /// </summary>
    private List<CachedTimeInterval> SubtractBreakIntervals(
        List<CachedTimeInterval> freeIntervals, 
        List<Domain.Entities.AvailabilityBreak> breaks)
    {
        var result = new List<CachedTimeInterval>();

        foreach (var interval in freeIntervals)
        {
            var currentIntervals = new List<CachedTimeInterval> { interval };

            foreach (var breakTime in breaks)
            {
                var breakInterval = new CachedTimeInterval(breakTime.BreakStartTime, breakTime.BreakEndTime);
                currentIntervals = SubtractSingleInterval(currentIntervals, breakInterval);
            }

            result.AddRange(currentIntervals);
        }

        return result;
    }

    /// <summary>
    /// Subtract occupied intervals (appointments) from free intervals
    /// </summary>
    private List<CachedTimeInterval> SubtractOccupiedIntervals(
        List<CachedTimeInterval> freeIntervals, 
        List<OccupiedSlot> occupiedSlots)
    {
        var result = new List<CachedTimeInterval>();

        foreach (var interval in freeIntervals)
        {
            var currentIntervals = new List<CachedTimeInterval> { interval };

            foreach (var occupied in occupiedSlots)
            {
                var occupiedInterval = new CachedTimeInterval(occupied.StartTime, occupied.EndTime);
                currentIntervals = SubtractSingleInterval(currentIntervals, occupiedInterval);
            }

            result.AddRange(currentIntervals);
        }

        return result;
    }

    /// <summary>
    /// Subtract a single interval from a list of intervals
    /// </summary>
    private List<CachedTimeInterval> SubtractSingleInterval(
        List<CachedTimeInterval> intervals, 
        CachedTimeInterval toSubtract)
    {
        var result = new List<CachedTimeInterval>();

        foreach (var interval in intervals)
        {
            if (!interval.OverlapsWith(toSubtract))
            {
                // No overlap, keep original interval
                result.Add(interval);
            }
            else
            {
                // There's overlap, need to split the interval
                
                // Part before overlap
                if (interval.Start < toSubtract.Start)
                {
                    result.Add(new CachedTimeInterval(interval.Start, toSubtract.Start));
                }

                // Part after overlap
                if (interval.End > toSubtract.End)
                {
                    result.Add(new CachedTimeInterval(toSubtract.End, interval.End));
                }
            }
        }

        return result;
    }

    /// <summary>
    /// Filter intervals that have at least the minimum required duration
    /// </summary>
    private List<CachedTimeInterval> FilterIntervalsByMinimumDuration(
        List<CachedTimeInterval> intervals, 
        int minimumMinutes)
    {
        return intervals.Where(interval => interval.DurationMinutes >= minimumMinutes).ToList();
    }

    /// <summary>
    /// Convert free intervals to individual slots
    /// </summary>
    private List<TimeSlot> ConvertIntervalsToSlots(
        List<CachedTimeInterval> freeIntervals, 
        int durationMinutes, 
        int bufferMinutes)
    {
        var finalSlots = new List<TimeSlot>();
        var totalMinutes = durationMinutes + bufferMinutes;
        
        // Define increment based on buffer:
        // - If bufferMinutes > 0, use exactly the buffer value as increment
        // - If bufferMinutes = 0, use full duration (no overlap)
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