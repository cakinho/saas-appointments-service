using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Client;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Catalog;

public class GetAllCatalogHandler : IRequestHandler<GetCatalogListQuery, List<Domain.Entities.Catalog>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCatalogHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Domain.Entities.Catalog>> Handle(GetCatalogListQuery request, CancellationToken cancellationToken)
    {
        return await _context.Set<Domain.Entities.Catalog>().ToListAsync(cancellationToken);
    }
}