using MediatR;

namespace CoreService.Application.Requests;

public class AddOrderItemRequest : IRequest
{
    public string OrderId { get; set; }
    public string CatalogId { get; set; } // Pode ser ProdutoId ou ServicoId
    public decimal UnitPrice { get; set; }
    public int Quantify { get; set; }
}