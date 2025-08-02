using CoreService.Application.DTOs;

namespace CoreService.Application.Interfaces;

public interface ITimeSlotGeneratorService
{
    Task<List<TimeSlot>> GenerateAvailableSlotsAsync(
        string userId, 
        DateTime date, 
        int durationMinutes, 
        int? bufferMinutes, 
        CancellationToken cancellationToken = default);
}