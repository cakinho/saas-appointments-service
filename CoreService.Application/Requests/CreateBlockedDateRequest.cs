using MediatR;

namespace CoreService.Application.Requests;

public class CreateBlockedDateRequest : IRequest<string>
{
    public string UserId { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;  // Aceita "2024-01-15"
    public string EndDate { get; set; } = string.Empty;    // Aceita "2024-01-20"
    public string? Reason { get; set; }
}