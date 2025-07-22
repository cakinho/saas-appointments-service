using System.Text.Json.Serialization;
using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class OrderItem : BaseEntity
{
    public decimal UnitPrice { get; set; }
    public int Quantify { get; set; }
    public decimal TotalValue => UnitPrice * Quantify;
    public decimal CommissionValue { get; set; }
    public string CatalogId { get; set; }
    [JsonIgnore]
    public Catalog Catalog { get; set; }
    public string OrderId { get; set; }
}