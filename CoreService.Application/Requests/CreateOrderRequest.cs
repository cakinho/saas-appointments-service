using MediatR;

namespace CoreService.Application.Requests;

public record CreateOrderCommand(string ClienteId, List<CreateOrderItemDto>? Itens) : IRequest<string>;

public class CreateOrderItemDto
{
    public string CatalogId { get; set; }
    public int Quantidade { get; set; }
}
