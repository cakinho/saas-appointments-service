using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class ProfessionalPublicLink : BaseEntity
{
    public int User { get; set; }
    public int BusinessId { get; set; }
    public string LinkToken { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset? ExpiresAt { get; set; }
    public int? MaxUses { get; set; }
    public int CurrentUses { get; set; } = 0;
    public string Settings { get; set; } = "{}";
    public DateTimeOffset UpdatedAt { get; set; }
    public int? CreatedBy { get; set; }
    
    // Construtor padrão
    public ProfessionalPublicLink() : base()
    {
    }

    // Construtor para seed data
    public ProfessionalPublicLink(string id, DateTimeOffset createdAt) : base(id, createdAt)
    {
    }
}