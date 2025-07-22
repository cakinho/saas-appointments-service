using MediatR;

namespace CoreService.Application.Queries.Client;

public class GetClientsByFilterQuery : IRequest<List<ClientDto>>
{
    public string Busca { get; set; }

    public GetClientsByFilterQuery(string busca)
    {
        Busca = busca;
    }
}