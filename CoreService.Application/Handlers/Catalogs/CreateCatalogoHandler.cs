using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;

namespace CoreService.Application.Handlers.Catalog;

public class CreateCatalogoHandler  : IRequestHandler<CreateCatalogRequest, string>
{
    private readonly IApplicationDbContext _context;

    public CreateCatalogoHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> Handle(CreateCatalogRequest request, CancellationToken cancellationToken)
    {
        var catalogo = new Domain.Entities.Catalog
        {
            Name = request.Name,
            Price = request.UnitValue,
            Type = request.Type,
            Stock = request.Stock,
        };

        await _context.AddAsync(catalogo, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return catalogo.Id;
    }
}