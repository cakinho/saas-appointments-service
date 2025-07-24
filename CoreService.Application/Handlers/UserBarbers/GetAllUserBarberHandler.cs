using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Client;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.UserBarbers;

public class GetAllUserBarberHandler : IRequestHandler<GetUserBarberListQuery, List<CoreService.Domain.Entities.User>>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public GetAllUserBarberHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<List<CoreService.Domain.Entities.User>> Handle(GetUserBarberListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users.AsQueryable();

        // Validação de multi-tenancy obrigatória - sempre filtrar pelo BusinessId do usuário logado
        var userBusinessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(userBusinessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");
        
        query = query.Where(u => u.BusinessId == userBusinessId);

        // Filtrar por IsActive
        if (request.IsActive.HasValue)
        {
            query = query.Where(u => u.IsActive == request.IsActive.Value);
        }

        // Filtrar por Name
        if (!string.IsNullOrEmpty(request.Name))
        {
            query = query.Where(u => u.Name.Contains(request.Name));
        }

        return await query.ToListAsync(cancellationToken);
    }
}