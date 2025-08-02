using MediatR;

namespace CoreService.Application.Requests;

public class CreateProfessionalServiceRequest : IRequest<string>
{
    public string ServiceId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
}