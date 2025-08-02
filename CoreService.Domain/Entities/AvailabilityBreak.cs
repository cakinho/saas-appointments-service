using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class AvailabilityBreak : BaseEntity
{
    public string AvailabilityRuleId { get; set; } = string.Empty;
    public TimeOnly BreakStartTime { get; set; }
    public TimeOnly BreakEndTime { get; set; }
    public string BusinessId { get; set; } = string.Empty;
    public DateTimeOffset UpdatedAt { get; set; }
    
    // Navegação removida - Business não existe mais
    
    // Construtor padrão
    public AvailabilityBreak() : base()
    {
    }

    // Construtor para seed data
    public AvailabilityBreak(string id, DateTimeOffset createdAt) : base(id, createdAt)
    {
    }
}