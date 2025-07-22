using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;

namespace CoreService.Application.Handlers.Client;

public class CreateClienteHandler : IRequestHandler<CreateClienteRequest, string>

{
    private readonly IApplicationDbContext _context;

    public CreateClienteHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> Handle(CreateClienteRequest request, CancellationToken cancellationToken)
    {
        var cliente = new Domain.Entities.Client
        {
            Name = request.Name,
            Phone = request.Phone,
            Email = request.Email
        };

        await _context.AddAsync(cliente, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return cliente.Id;
    }
}