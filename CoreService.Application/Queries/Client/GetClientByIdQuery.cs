using MediatR;

namespace CoreService.Application.Queries.Client;

public class GetClientByIdQuery : IRequest<ClientDto>
{
    public string ClienteId { get; set; }
    public GetClientByIdQuery(string clienteId) => ClienteId = clienteId;
}