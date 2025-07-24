using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Client;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Catalog;

public class GetAllCatalogHandler : IRequestHandler<GetCatalogListQuery, List<Domain.Entities.Catalog>>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public GetAllCatalogHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<List<Domain.Entities.Catalog>> Handle(GetCatalogListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Set<Domain.Entities.Catalog>().AsQueryable();

        // Validação de multi-tenancy obrigatória - sempre filtrar pelo BusinessId do usuário logado
        var userBusinessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(userBusinessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");
        
        query = query.Where(c => c.BusinessId == userBusinessId);

        // Filtrar por Type (Service/Product)
        if (request.Type.HasValue)
        {
            query = query.Where(c => c.Type == request.Type.Value);
        }

        // Filtrar por Status (Active/Inactive)
        if (request.Status.HasValue)
        {
            query = query.Where(c => c.Status == request.Status.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }
}