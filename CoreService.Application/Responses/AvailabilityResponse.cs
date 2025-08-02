using CoreService.Application.DTOs;

namespace CoreService.Application.Responses;

public class AvailabilityResponse
{
    public string Message { get; set; } = string.Empty;
    public List<TimeSlot> AvailableSlots { get; set; } = new List<TimeSlot>();
}