using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using CoreService.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.User;

public class CreateBarberHandler : IRequestHandler<CreateBarberRequest, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IHashService _hashService;

    public CreateBarberHandler(IApplicationDbContext context, IHashService hashService)
    {
        _context = context;
        _hashService = hashService;
    }

    public async Task<string> Handle(CreateBarberRequest request, CancellationToken cancellationToken)
    {
        var query = _context.Set<Domain.Entities.User>().AsQueryable();
        query = query.Where(u => u.Email == request.Email);
        var usuarioExistente = await query.FirstOrDefaultAsync(cancellationToken);

        if (usuarioExistente != null)
        {
            throw new Exception("Já existe um barbeiro cadastrado com este e-mail.");
        }

        var senhaHash = _hashService.Hash(request.Senha);
        var usuario = new UserBarber(
            request.Nome,
            request.Email,
            senhaHash,
            request.Telefone);
        
        await _context.AddAsync(usuario, cancellationToken);

        // Comissão produto
        if (request.PercentualProduto.HasValue)
        {
            var comissaoProduto = new CommissionRule()
            {
                UserId = usuario.Id,
                Type = CommissionRuleType.Product,
                Percentual = request.PercentualProduto.Value,
                Status = CommissionRuleStatus.Active
            };
            await _context.AddAsync(comissaoProduto, cancellationToken);
        }

        // Comissão serviço
        if (request.PercentualServico.HasValue)
        {
            var comissaoServico = new CommissionRule()
            {
                UserId = usuario.Id,
                Type = CommissionRuleType.Service,
                Percentual = request.PercentualServico.Value,
                Status = CommissionRuleStatus.Active
            };
            await _context.AddAsync(comissaoServico, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return usuario.Id;
    }
}