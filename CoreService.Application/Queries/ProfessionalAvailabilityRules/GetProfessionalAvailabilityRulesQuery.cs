using MediatR;
using CoreService.Application.DTOs;

namespace CoreService.Application.Queries.ProfessionalAvailabilityRules;

public class GetProfessionalAvailabilityRulesQuery : IRequest<List<ProfessionalAvailabilityRuleResponseDto>>
{
    public string? UserId { get; set; }
    public string? BusinessId { get; set; }
    public int? DayOfWeek { get; set; }
}