namespace CoreService.Application.DTOs;

public class WorkingHours
{
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public List<AvailabilityBreakDto> Breaks { get; set; } = new List<AvailabilityBreakDto>();
}