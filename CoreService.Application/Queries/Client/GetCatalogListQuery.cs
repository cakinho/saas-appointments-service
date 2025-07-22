using CoreService.Domain.Entities;
using MediatR;

namespace CoreService.Application.Queries.Client;

public class GetCatalogListQuery : IRequest<List<Catalog>> { }