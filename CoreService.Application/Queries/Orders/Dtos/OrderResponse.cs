namespace CoreService.Application.Queries.Orders.Dtos;

public class OrderResponse
{
    public string ClienteNome { get; set; }
    public string Status { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTimeOffset Data { get; set; }
    public string Id { get; set; }
}