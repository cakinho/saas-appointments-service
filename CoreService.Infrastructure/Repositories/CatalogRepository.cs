using CoreService.Application.Common.Interfaces;
using CoreService.Domain.Entities;
using CoreService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Infrastructure.Repositories;

public class CatalogRepository : ICatalogRepository
{
    private readonly IApplicationDbContext _context;

    public CatalogRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Catalog> ObterPorIdAsync(string id)
    {
        return await _context.Catalogs
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AtualizarAsync(Catalog catalog, CancellationToken cancellationToken)
    {
        _context.Catalogs.Update(catalog);
        await _context.SaveChangesAsync(cancellationToken);
    }
}