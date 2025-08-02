using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class Appointment : BaseEntity
{
    public string ClientName { get; set; } = string.Empty;
    public string? ClientPhone { get; set; }
    public string? ClientEmail { get; set; }
    public DateTimeOffset DateTime { get; set; }
    public DateTimeOffset? EndTime { get; set; }
    public string User { get; set; } = string.Empty;
    public string ServiceId { get; set; } = string.Empty;
    public string Status { get; set; } = "agendado";
    public string BusinessId { get; set; } = string.Empty;
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? AwaitingResponseSince { get; set; }
    public DateTimeOffset? HumanConfirmationDate { get; set; }
    public string? RescheduledTo { get; set; }
    public string? RescheduledFrom { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset? ArchivedAt { get; set; }
    public string? ArchiveReason { get; set; }
    public string ArchivedBy { get; set; } = "system";
    
    // Construtor padrão
    public Appointment() : base()
    {
    }

    // Construtor para seed data
    public Appointment(string id, DateTimeOffset createdAt) : base(id, createdAt)
    {
    }
}