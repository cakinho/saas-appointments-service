using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class ProfessionalAvailabilityRule : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string Timezone { get; set; } = "America/Sao_Paulo";
    public int MinimumNoticeHours { get; set; } = 1;
    public string BusinessId { get; set; } = string.Empty;
    public DateTimeOffset UpdatedAt { get; set; }
    
    // Propriedade de navegação para AvailabilityBreaks
    public List<AvailabilityBreak> AvailabilityBreaks { get; set; } = new List<AvailabilityBreak>();
    
    // Navegação removida - User e Business não existem mais
    
    // Construtor padrão
    public ProfessionalAvailabilityRule() : base()
    {
    }

    // Construtor para seed data
    public ProfessionalAvailabilityRule(string id, DateTimeOffset createdAt) : base(id, createdAt)
    {
    }
}