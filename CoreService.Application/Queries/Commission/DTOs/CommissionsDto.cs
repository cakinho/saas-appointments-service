
namespace CoreService.Application.Queries.Commission.DTOS;

public class CommissionsDto
{
    public string Id { get; set; }
    public string OrderId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? BarberId { get; set; }
    public decimal TotalValue { get; set; }
}