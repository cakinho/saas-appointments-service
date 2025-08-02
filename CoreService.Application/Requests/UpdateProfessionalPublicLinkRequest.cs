using MediatR;

namespace CoreService.Application.Requests;

public class UpdateProfessionalPublicLinkRequest : IRequest
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string BusinessId { get; set; } = string.Empty;
    public string LinkToken { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset? ExpiresAt { get; set; }
    public int? MaxUses { get; set; }
    public int CurrentUses { get; set; } = 0;
    public string Settings { get; set; } = "{}";
    public int? CreatedBy { get; set; }
}