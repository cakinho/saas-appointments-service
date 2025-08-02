using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;

namespace CoreService.Application.Handlers.Appointments;

public class CreateAppointmentHandler : BaseAppointmentHandler, IRequestHandler<CreateAppointmentRequest, string>
{
    public CreateAppointmentHandler(IApplicationDbContext context, IUserContextService userContextService)
        : base(context, userContextService)
    {
    }

    public async Task<string> Handle(CreateAppointmentRequest request, CancellationToken cancellationToken)
    {
        var businessId = GetBusinessId();

        // Validar se o serviço existe
        await ValidateServiceExists(request.ServiceId, request.User, businessId, cancellationToken);

        // Validar se não há conflito de horário
        await ValidateTimeConflict(request.User, request.DateTime, request.EndTime, businessId, cancellationToken);

        var appointment = new Appointment
        {
            ClientName = request.ClientName,
            ClientPhone = request.ClientPhone,
            ClientEmail = request.ClientEmail,
            DateTime = request.DateTime,
            EndTime = request.EndTime,
            User = request.User,
            ServiceId = request.ServiceId,
            Status = request.Status,
            BusinessId = businessId,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _context.Appointments.AddAsync(appointment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Note: No cache invalidation needed for appointments as per Requirement 4.4
        // Appointments are never cached and always fetched fresh from database (Requirement 2.4)

        return appointment.Id;
    }
}