using MediatR;
using CoreService.Application.DTOs;

namespace CoreService.Application.Requests;

public class UpdateProfessionalAvailabilityRuleRequest : IRequest
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public int DayOfWeek { get; set; }
    public string StartTime { get; set; } = string.Empty;  // Aceita "08:00"
    public string EndTime { get; set; } = string.Empty;    // Aceita "20:00"
    public string Timezone { get; set; } = "America/Sao_Paulo";
    public int MinimumNoticeHours { get; set; } = 1;
    public string BusinessId { get; set; } = string.Empty;
    public List<AvailabilityBreakDto> Breaks { get; set; } = new List<AvailabilityBreakDto>();
}