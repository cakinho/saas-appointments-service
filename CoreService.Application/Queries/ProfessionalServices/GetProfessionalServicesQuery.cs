using MediatR;

namespace CoreService.Application.Queries.ProfessionalServices;

public class GetProfessionalServicesQuery : IRequest<List<CoreService.Domain.Entities.ProfessionalService>>
{
    public string? UserId { get; set; }
    public string? ServiceId { get; set; }
    public string? BusinessId { get; set; }
}