using MediatR;

namespace CoreService.Application.Requests;

public class CreateClienteRequest : IRequest<string>
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
}