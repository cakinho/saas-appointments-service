using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;

namespace CoreService.Application.Handlers.Catalog;

public class CreateCatalogoHandler  : IRequestHandler<CreateCatalogRequest, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public CreateCatalogoHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<string> Handle(CreateCatalogRequest request, CancellationToken cancellationToken)
    {
        // Validação de multi-tenancy - garantir que o catálogo seja criado para o negócio correto
        var userBusinessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(userBusinessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var catalogo = new Domain.Entities.Catalog
        {
            Name = request.Name,
            Price = request.UnitValue,
            Type = request.Type,
            Stock = request.Stock,
            Description = request.Description,
            Duration = request.Duration,
            BufferMinutos = request.BufferMinutos,
            BusinessId = userBusinessId
        };

        await _context.AddAsync(catalogo, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return catalogo.Id;
    }
}