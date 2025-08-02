using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.Appointments;
using CoreService.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.Appointments;

public class GetAppointmentsHandler : IRequestHandler<GetAppointmentsQuery, List<AppointmentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public GetAppointmentsHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<List<AppointmentDto>> Handle(GetAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var query = _context.Appointments
            .Where(a => a.BusinessId == businessId && a.IsActive)
            .AsQueryable();

        // Aplicar filtros
        if (!string.IsNullOrEmpty(request.Id))
        {
            query = query.Where(a => a.Id == request.Id);
        }

        if (!string.IsNullOrEmpty(request.ClientName))
        {
            query = query.Where(a => a.ClientName.Contains(request.ClientName));
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(a => a.DateTime >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(a => a.DateTime <= request.EndDate.Value);
        }

        if (!string.IsNullOrEmpty(request.User))
        {
            query = query.Where(a => a.User == request.User);
        }

        if (!string.IsNullOrEmpty(request.ServiceId))
        {
            query = query.Where(a => a.ServiceId == request.ServiceId);
        }

        var appointments = await query
            .OrderBy(a => a.DateTime)
            .Select(a => new AppointmentDto
            {
                Id = a.Id,
                ClientName = a.ClientName,
                ClientPhone = a.ClientPhone,
                ClientEmail = a.ClientEmail,
                DateTime = a.DateTime,
                EndTime = a.EndTime,
                User = a.User,
                ServiceId = a.ServiceId,
                Status = a.Status,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return appointments;
    }
}