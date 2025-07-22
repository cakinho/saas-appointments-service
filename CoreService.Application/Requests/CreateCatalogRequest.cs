using CoreService.Domain.Enumerations;
using MediatR;

namespace CoreService.Application.Requests;

public class CreateCatalogRequest : IRequest<string>
{
    public string Name { get; set; }
    public decimal UnitValue { get; set; }
    public CatalogTypeEnum Type { get; set; }
    public int Stock { get; set; }
}