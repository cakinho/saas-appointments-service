namespace CoreService.Application.DTOs;

public class AvailabilityBreakDto
{
    public string BreakStartTime { get; set; } = string.Empty;  // Aceita "12:00"
    public string BreakEndTime { get; set; } = string.Empty;    // Aceita "13:00"
}