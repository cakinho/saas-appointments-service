using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using CoreService.Domain.Enumerations;
using CoreService.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UserEntity = CoreService.Domain.Entities.User;

namespace CoreService.Application.Handlers.Users;

public class CreateBarberHandler : IRequestHandler<CreateBarberRequest, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IHashService _hashService;
    private readonly IUserContextService _userContextService;

    public CreateBarberHandler(IApplicationDbContext context, IHashService hashService, IUserContextService userContextService)
    {
        _context = context;
        _hashService = hashService;
        _userContextService = userContextService;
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

        var user = new UserEntity
        {
            Name = request.Nome,
            Email = request.Email,
            PasswordHash = senhaHash,
            Rules = UserRules.User,
            Phone = request.Telefone,
            IsActive = true,
            BusinessId = _userContextService.BusinessId,
            IsMainProfile = false,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.AddAsync(user, cancellationToken);

        // Comissão produto
        if (request.PercentualProduto.HasValue)
        {
            var comissaoProduto = new CommissionRule()
            {
                UserId = user.Id,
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
                UserId = user.Id,
                Type = CommissionRuleType.Service,
                Percentual = request.PercentualServico.Value,
                Status = CommissionRuleStatus.Active
            };
            await _context.AddAsync(comissaoServico, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}