using MediatR;

namespace CoreService.Application.Requests;

public class UpdateOrderItemsRequest : IRequest
{
    public string OrderId { get; set; }
    public List<UpdateOrderItemsDto> UpdateOrderItems { get; set; } = new();
}

public class UpdateOrderItemsDto
{
    public string CatalogId { get; set; }
    public int Quantify { get; set; }
}