using MediatR;

namespace CoreService.Application.Requests;

public class CreateAppointmentRequest : IRequest<string>
{
    public string ClientName { get; set; } = string.Empty;
    public string? ClientPhone { get; set; }
    public string? ClientEmail { get; set; }
    public DateTimeOffset DateTime { get; set; }
    public DateTimeOffset? EndTime { get; set; }
    public string User { get; set; } = string.Empty;
    public string ServiceId { get; set; } = string.Empty;
    public string Status { get; set; } = "agendado";
    public string? BusinessId { get; set; }
}