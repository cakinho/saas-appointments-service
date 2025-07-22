using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Client;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Client;

public class GetClienteByIdHandler : IRequestHandler<GetClientByIdQuery, ClientDto>
{
    private readonly IApplicationDbContext _context;

    public GetClienteByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ClientDto> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
    {
        var cliente = await _context.Set<Domain.Entities.Client>()
            .FirstOrDefaultAsync(c => c.Id == request.ClienteId, cancellationToken);

        if (cliente == null)
            throw new KeyNotFoundException("Cliente não encontrado.");

        return new ClientDto
        {
            Id = cliente.Id,
            Name = cliente.Name,
            Phone = cliente.Phone,
            Email = cliente.Email
        };
    }
}
