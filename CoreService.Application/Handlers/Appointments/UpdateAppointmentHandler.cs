using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Appointments;

public class UpdateAppointmentHandler : BaseAppointmentHandler, IRequestHandler<UpdateAppointmentRequest, Unit>
{
    public UpdateAppointmentHandler(IApplicationDbContext context, IUserContextService userContextService)
        : base(context, userContextService)
    {
    }

    public async Task<Unit> Handle(UpdateAppointmentRequest request, CancellationToken cancellationToken)
    {
        var businessId = GetBusinessId();

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == request.Id && a.BusinessId == businessId, cancellationToken);

        if (appointment == null)
            throw new KeyNotFoundException("Agendamento não encontrado.");

        // Validar se o serviço existe
        await ValidateServiceExists(request.ServiceId, request.User, businessId, cancellationToken);

        // Validar se não há conflito de horário (excluindo o próprio agendamento)
        await ValidateTimeConflict(request.User, request.DateTime, request.EndTime, businessId, cancellationToken, request.Id);

        // Atualizar os dados
        appointment.ClientName = request.ClientName;
        appointment.ClientPhone = request.ClientPhone;
        appointment.ClientEmail = request.ClientEmail;
        appointment.DateTime = request.DateTime;
        appointment.EndTime = request.EndTime;
        appointment.User = request.User;
        appointment.ServiceId = request.ServiceId;
        appointment.Status = request.Status;
        appointment.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Note: No cache invalidation needed for appointments as per Requirement 4.4
        // Appointments are never cached and always fetched fresh from database (Requirement 2.4)

        return Unit.Value;
    }
}