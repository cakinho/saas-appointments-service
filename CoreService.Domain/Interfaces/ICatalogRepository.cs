using CoreService.Domain.Entities;

namespace CoreService.Domain.Interfaces;

public interface ICatalogRepository
{
    Task<Catalog> ObterPorIdAsync(string itemAtualizadoCatalogoId);
    Task AtualizarAsync(Catalog catalog, CancellationToken cancellationToken);
}