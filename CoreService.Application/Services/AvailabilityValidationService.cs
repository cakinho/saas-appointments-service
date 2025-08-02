using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Services;

public class AvailabilityValidationService : IAvailabilityValidationService
{
    private readonly IApplicationDbContext _context;

    public AvailabilityValidationService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task ValidateAsync(CalculateAvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        // Validação de parâmetros básicos
        ValidateBasicParameters(request);

        // Validação se profissional oferece o serviço específico
        await ValidateProfessionalServiceAsync(request.UserId, request.ServiceId, cancellationToken);

        // Validação de tempo mínimo de antecedência
        await ValidateMinimumNoticeAsync(request.UserId, request.Date, cancellationToken);
    }

    private static void ValidateBasicParameters(CalculateAvailabilityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            throw new ArgumentException("UserId é obrigatório", nameof(request.UserId));

        if (string.IsNullOrWhiteSpace(request.ServiceId))
            throw new ArgumentException("ServiceId é obrigatório", nameof(request.ServiceId));

        if (request.Duration <= 0)
            throw new ArgumentException("Duration deve ser maior que 0", nameof(request.Duration));

        if (request.BufferMinutos.HasValue && request.BufferMinutos.Value < 0)
            throw new ArgumentException("BufferMinutos deve ser maior ou igual a 0", nameof(request.BufferMinutos));

        if (request.Date.Date < DateTime.Today)
            throw new ArgumentException("Date não pode ser no passado", nameof(request.Date));
    }

    private async Task ValidateProfessionalServiceAsync(string userId, string serviceId, CancellationToken cancellationToken)
    {
        var professionalServiceExists = await _context.ProfessionalServices
            .AnyAsync(ps => ps.UserId == userId && ps.ServiceId == serviceId, cancellationToken);

        if (!professionalServiceExists)
            throw new InvalidOperationException($"Profissional {userId} não oferece o serviço {serviceId}");
    }

    private async Task ValidateMinimumNoticeAsync(string userId, DateTime requestDate, CancellationToken cancellationToken)
    {
        var dayOfWeek = (int)requestDate.DayOfWeek;
        
        var availabilityRule = await _context.ProfessionalAvailabilityRules
            .FirstOrDefaultAsync(par => par.UserId == userId && par.DayOfWeek == dayOfWeek, cancellationToken);

        if (availabilityRule == null)
            return; // Se não há regra para o dia, não há validação de tempo mínimo

        var minimumDateTime = DateTime.Now.AddHours(availabilityRule.MinimumNoticeHours);
        
        if (requestDate < minimumDateTime)
            throw new InvalidOperationException($"Agendamento deve ser feito com pelo menos {availabilityRule.MinimumNoticeHours} horas de antecedência");
    }
}