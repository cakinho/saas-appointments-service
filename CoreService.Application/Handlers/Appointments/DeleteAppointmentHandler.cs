using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Appointments;

public class DeleteAppointmentHandler : IRequestHandler<DeleteAppointmentRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public DeleteAppointmentHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<Unit> Handle(DeleteAppointmentRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == request.Id && a.BusinessId == businessId, cancellationToken);

        if (appointment == null)
            throw new KeyNotFoundException("Agendamento não encontrado.");

        // Soft delete - marcar como inativo ao invés de deletar fisicamente
        appointment.IsActive = false;
        appointment.ArchivedAt = DateTimeOffset.UtcNow;
        appointment.ArchiveReason = "deleted";
        appointment.ArchivedBy = "user";
        appointment.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Note: No cache invalidation needed for appointments as per Requirement 4.4
        // Appointments are never cached and always fetched fresh from database (Requirement 2.4)

        return Unit.Value;
    }
}