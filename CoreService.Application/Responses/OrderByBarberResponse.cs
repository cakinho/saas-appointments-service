namespace CoreService.Application.Responses;

public class OrderByBarberResponse
{
    public string Id { get; set; }
    public string ClienteId { get; set; }
    public string Status { get; set; }
    public decimal TotalValue { get; set; }
    public decimal Commission { get; set; }
    public DateTimeOffset Data { get; set; }

}