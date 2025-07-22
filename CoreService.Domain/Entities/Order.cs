using System.Text.Json.Serialization;
using CoreService.Domain.Common;
using CoreService.Domain.Enumerations;

namespace CoreService.Domain.Entities
{
    public class Order : BaseEntity
    {
        public string? BarberId { get; set; }
        public string ClientId { get; set; }
        [JsonIgnore]
        public Client Client { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new();
        public decimal TotalValue => OrderItems.Sum(i => i.TotalValue);
        public OrderStatusEnum Status { get; set; } = OrderStatusEnum.InProgress;
        public decimal TotalCommission { get; set; }
    }
}
