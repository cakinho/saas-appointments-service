using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class ProfessionalService : BaseEntity
{
    public string ServiceId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
    public DateTimeOffset UpdatedAt { get; set; }
    
    // Construtor padrão
    public ProfessionalService() : base()
    {
    }

    // Construtor para seed data
    public ProfessionalService(string id, DateTimeOffset createdAt) : base(id, createdAt)
    {
    }
}