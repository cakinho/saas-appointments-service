using MediatR;
using CoreService.Application.DTOs;

namespace CoreService.Application.Queries.Appointments;

public class GetAppointmentsQuery : IRequest<List<AppointmentDto>>
{
    public string? Id { get; set; }
    public string? ClientName { get; set; }
    public string? Status { get; set; }
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
    public string? User { get; set; }
    public string? ServiceId { get; set; }
}