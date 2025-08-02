using CoreService.Domain.Entities;

namespace CoreService.Application.Models;

public class AvailabilityData
{
    public string UserId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public ProfessionalAvailabilityRule? AvailabilityRule { get; set; }
    public List<ProfessionalService> Services { get; set; } = new List<ProfessionalService>();
    public List<BlockedDate> BlockedDates { get; set; } = new List<BlockedDate>();
    public DateTime CachedAt { get; set; }
}