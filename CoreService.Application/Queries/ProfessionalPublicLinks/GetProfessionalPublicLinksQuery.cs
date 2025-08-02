using MediatR;

namespace CoreService.Application.Queries.ProfessionalPublicLinks;

public class GetProfessionalPublicLinksQuery : IRequest<List<CoreService.Domain.Entities.ProfessionalPublicLink>>
{
    public string? UserId { get; set; }
    public string? BusinessId { get; set; }
    public string? LinkToken { get; set; }
    public bool? IsActive { get; set; }
}