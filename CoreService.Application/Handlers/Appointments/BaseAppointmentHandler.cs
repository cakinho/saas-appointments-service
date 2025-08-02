using CoreService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Appointments;

public abstract class BaseAppointmentHandler
{
    protected readonly IApplicationDbContext _context;
    protected readonly IUserContextService _userContextService;

    protected BaseAppointmentHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    protected string GetBusinessId()
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");
        
        return businessId;
    }

    protected async Task ValidateServiceExists(string serviceId, string userId, string businessId, CancellationToken cancellationToken)
    {
        // Verificar se o serviço existe e está associado ao profissional
        var serviceExists = await _context.ProfessionalServices
            .AnyAsync(ps => ps.ServiceId == serviceId 
                         && ps.UserId == userId 
                         && ps.BusinessId == businessId, 
                      cancellationToken);

        if (!serviceExists)
            throw new ArgumentException("Serviço não encontrado ou não está associado ao profissional.");
    }

    protected async Task ValidateTimeConflict(string userId, DateTimeOffset dateTime, DateTimeOffset? endTime, 
        string businessId, CancellationToken cancellationToken, string? excludeAppointmentId = null)
    {
        var appointmentEndTime = endTime ?? dateTime.AddHours(1); // Default 1 hora se não especificado

        var conflictQuery = _context.Appointments
            .Where(a => a.User == userId 
                     && a.BusinessId == businessId
                     && a.Status != "cancelado"
                     && ((a.DateTime < appointmentEndTime && (a.EndTime ?? a.DateTime.AddHours(1)) > dateTime)));

        // Excluir o próprio agendamento se for uma atualização
        if (!string.IsNullOrEmpty(excludeAppointmentId))
        {
            conflictQuery = conflictQuery.Where(a => a.Id != excludeAppointmentId);
        }

        var hasConflict = await conflictQuery.AnyAsync(cancellationToken);

        if (hasConflict)
            throw new ArgumentException("Já existe um agendamento neste horário para o profissional.");
    }
}