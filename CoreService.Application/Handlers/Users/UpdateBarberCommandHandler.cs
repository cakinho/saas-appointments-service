using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.User;

public class UpdateBarberCommandHandler : IRequestHandler<UpdateBarberRequest>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserAccessor _userAccessor;

    public UpdateBarberCommandHandler(
        IApplicationDbContext context,
        IUserAccessor userAccessor)
    {
        _context = context;
        _userAccessor = userAccessor;
    }

    public async Task<Unit> Handle(UpdateBarberRequest request, CancellationToken cancellationToken)
    {
        var userId = _userAccessor.GetUserId();

        if (request.Id != userId)
            throw new UnauthorizedAccessException("Você só pode atualizar seus próprios dados.");

        var barber = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (barber == null)
            throw new KeyNotFoundException("Barbeiro não encontrado.");

        // Validação de multi-tenancy - verificar se o barbeiro pertence ao mesmo negócio do usuário logado
        // Como não temos acesso ao BusinessId via IUserAccessor, vamos buscar o usuário logado
        var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (currentUser != null && barber.BusinessId != currentUser.BusinessId)
            throw new UnauthorizedAccessException("Você não tem permissão para atualizar este barbeiro.");

        barber.Email = request.Email;
        barber.Phone = request.Telefone;

        _context.Users.Update(barber);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}