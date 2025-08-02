using CoreService.Application.DTOs;
using CoreService.Application.Models;

namespace CoreService.Application.Interfaces;

public interface ICachedTimeSlotGeneratorService
{
    Task<List<TimeSlot>> GenerateAvailableSlotsAsync(
        AvailabilityData availabilityData,
        DateTime date, 
        int durationMinutes, 
        int? bufferMinutes, 
        CancellationToken cancellationToken = default);
}