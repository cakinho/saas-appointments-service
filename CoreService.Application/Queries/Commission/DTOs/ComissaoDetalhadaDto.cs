namespace CoreService.Application.Queries.Commission.DTOS;

public class ComissaoDetalhadaDto
{
    public string OrderId { get; set; }
    public string NameClient { get; set; }
    public DateTimeOffset DataPedido { get; set; }
    public decimal GrossOrderValue { get; set; }
    public decimal TotalCommissionAmount { get; set; }
    public List<ComissaoItemDto> Itens { get; set; }
}

public class ComissaoItemDto
{
    public string NameItem { get; set; }
    public string Type { get; set; } // Produto ou Serviço
    public int Quantify { get; set; }
    public decimal PriceUnit { get; set; }
    public decimal TotalValue => PriceUnit * Quantify;
    public decimal CommissionValue { get; set; }
}