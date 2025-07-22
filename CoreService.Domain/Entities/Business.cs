using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class Business : BaseEntity
{
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public string Subdomain { get; set; }
    public string PlanId { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    // Propriedade de navegação
    public Plan Plan { get; set; }
}