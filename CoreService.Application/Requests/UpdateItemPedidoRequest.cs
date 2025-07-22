using MediatR;

namespace CoreService.Application.Requests;

public class UpdateItemPedidoRequest : IRequest
{
    public string OrderId { get; set; }
    public string ItemId { get; set; }
    public int Quantify { get; set; }
}