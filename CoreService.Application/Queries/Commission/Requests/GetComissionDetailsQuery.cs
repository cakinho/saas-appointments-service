using CoreService.Application.Queries.Commission.DTOS;
using MediatR;

namespace CoreService.Application.Queries.Commission.Requests;

public class GetComissionDetailsQuery: IRequest<ComissaoDetalhadaDto>
{
    public string ComissaoId { get; set; }
    public GetComissionDetailsQuery(string comissaoId)
    {
        ComissaoId = comissaoId;
    }
}