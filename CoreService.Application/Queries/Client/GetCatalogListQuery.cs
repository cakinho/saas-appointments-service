using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using MediatR;

namespace CoreService.Application.Queries.Client;

public class GetCatalogListQuery : IRequest<List<Catalog>> 
{
    public string BusinessId { get; set; }
    public CatalogTypeEnum? Type { get; set; }
    public CatalogStatus? Status { get; set; }
}