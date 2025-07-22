using System.Text.Json.Serialization;
using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class Commission : BaseEntity
{
    public string? UserId { get; set; }
    public string OrderId { get; set; }
    public decimal TotalValue { get; set; }
    [JsonIgnore]
    public Order Order { get; set; } = null!;
}