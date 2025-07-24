using CoreService.Domain.Entities;
using MediatR;

namespace CoreService.Application.Queries.Client;

public class GetUserBarberListQuery : IRequest<List<CoreService.Domain.Entities.User>>
{
    public string? BusinessId { get; set; }
    public bool? IsActive { get; set; }
    public string? Name { get; set; }
}