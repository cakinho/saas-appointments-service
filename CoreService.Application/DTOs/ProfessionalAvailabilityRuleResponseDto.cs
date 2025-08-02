using System;
using System.Collections.Generic;

namespace CoreService.Application.DTOs
{
    public class ProfessionalAvailabilityRuleResponseDto
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string BusinessId { get; set; }
        public int DayOfWeek { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Timezone { get; set; }
        public int MinimumNoticeHours { get; set; }
        public List<AvailabilityBreakResponseDto> Breaks { get; set; } = new List<AvailabilityBreakResponseDto>();
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }
    }

    public class AvailabilityBreakResponseDto
    {
        public string BreakStartTime { get; set; }
        public string BreakEndTime { get; set; }
    }
}