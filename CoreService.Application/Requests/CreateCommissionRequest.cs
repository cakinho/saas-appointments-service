using CoreService.Domain.Enumerations;
using MediatR;

namespace CoreService.Application.Requests;


public class CreateCommissionRequest : IRequest<Unit>
{
    public string BarbeiroId { get; set; } = string.Empty;
    public CommissionRuleType Regra { get; set; }
    public decimal Percentual { get; set; }
}