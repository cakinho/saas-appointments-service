using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Client;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Client;

public class GetClientesByFiltroHandler : IRequestHandler<GetClientsByFilterQuery, List<ClientDto>>
{
    private readonly IApplicationDbContext _context;

    public GetClientesByFiltroHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClientDto>> Handle(GetClientsByFilterQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Busca))
            return await _context.Set<Domain.Entities.Client>()
                .Select(c => new ClientDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email
                })
                .ToListAsync(cancellationToken);

        var filtro = request.Busca.Trim().ToLower();

        return await _context.Set<Domain.Entities.Client>()
            .Where(c =>
                c.Email.Contains(filtro.ToLower()) ||
                c.Name.Contains(filtro.ToLower()) ||
                c.Phone.Contains(filtro) ||
                c.Email.Contains(filtro.ToLower()))
            .Select(c => new ClientDto
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone,
                Email = c.Email
            })
            .ToListAsync(cancellationToken);
    }
}