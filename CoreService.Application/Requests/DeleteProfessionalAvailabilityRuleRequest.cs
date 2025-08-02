using MediatR;

namespace CoreService.Application.Requests;

public class DeleteProfessionalAvailabilityRuleRequest : IRequest<Unit>
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}