namespace CoreService.Application.DTOs;

public class AppointmentDto
{
    public string Id { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? ClientPhone { get; set; }
    public string? ClientEmail { get; set; }
    public DateTimeOffset DateTime { get; set; }
    public DateTimeOffset? EndTime { get; set; }
    public string User { get; set; } = string.Empty;
    public string ServiceId { get; set; } = string.Empty;
    public string Status { get; set; } = "agendado";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}