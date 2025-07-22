using CoreService.Domain.Common;
using CoreService.Domain.Enumerations;

namespace CoreService.Domain.Entities;

public class Catalog : BaseEntity
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public CatalogTypeEnum Type { get; set; }
    public CatalogStatus Status { get; set; } = CatalogStatus.Active;
    public string? Description { get; set; }
    public int? Duration { get; set; }
    public int? BufferMinutos { get; set; }
    public string BusinessId { get; set; }
    
    // Navegação (opcional)
    //public virtual Business Empresa { get; set; }
    
    public int Stock { get; set; }

    public void ReduzirEstoque(int itemAtualizadoQuantidade)
    {
        // if (itemAtualizadoQuantidade <= 0)
        //     throw new BusinessException("A quantidade deve ser maior que zero.");
        //
        // if (itemAtualizadoQuantidade > Estoque)
        //     throw new BusinessException($"Estoque insuficiente. Disponível: {Estoque}");

        Stock -= itemAtualizadoQuantidade;
    }

    public void AumentarEstoque(int itemAtualizadoQuantidade)
    {
        // if (itemAtualizadoQuantidade <= 0)
        //     throw new BusinessException("A quantidade deve ser maior que zero.");
        //
        // if (itemAtualizadoQuantidade > Estoque)
        //     throw new BusinessException($"Estoque insuficiente. Disponível: {Estoque}");

        Stock += itemAtualizadoQuantidade;
    }
}