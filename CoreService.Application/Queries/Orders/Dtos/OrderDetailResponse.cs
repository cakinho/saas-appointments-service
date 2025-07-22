namespace CoreService.Application.Queries.Orders.Dtos;

public class OrderDetailsDto
{
    public string Id { get; set; }
    public string ClienteId { get; set; }
    public string ClientName { get; set; }
    public DateTimeOffset Date { get; set; }
    public string Status { get; set; }
    public decimal TotalValue { get; set; }
    public decimal Commission { get; set; }
    public List<OrderItemDto> OrderItens { get; set; } = new();
}

public class OrderItemDto
{
    public string CatalogId { get; set; } // Pode ser ProdutoId ou ServicoId
    public string Name { get; set; }
    public string Type { get; set; } // Produto ou Serviço
    public decimal UnitPrice { get; set; }
    public int Quantify { get; set; }
    public decimal TotalValue { get; set; }
}