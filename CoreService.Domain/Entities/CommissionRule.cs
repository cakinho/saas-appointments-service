using CoreService.Domain.Common;
using CoreService.Domain.Enumerations;

namespace CoreService.Domain.Entities;

public class CommissionRule : BaseEntity
{
    public string? UserId { get; set; }
    public CommissionRuleType Type { get; set; }
    public decimal Percentual { get; set; }
    public CommissionRuleStatus Status { get; set; } = CommissionRuleStatus.Active;
}