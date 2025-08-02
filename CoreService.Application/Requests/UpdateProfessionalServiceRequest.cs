using MediatR;

namespace CoreService.Application.Requests;

public class UpdateProfessionalServiceRequest : IRequest
{
    public string Id { get; set; } = string.Empty;
    public string ServiceId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
}