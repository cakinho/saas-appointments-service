using CoreService.Domain.Common;

namespace CoreService.Domain.Entities;

public class BlockedDate : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public string BusinessId { get; set; } = string.Empty;
    public DateTimeOffset UpdatedAt { get; set; }
    
    // Navegação removida - User e Business não existem mais
    
    // Construtor
    public BlockedDate() { }
    
    public BlockedDate(string userId, DateTime startDate, DateTime endDate, string businessId, string? reason = null)
    {
        UserId = userId;
        StartDate = startDate;
        EndDate = endDate;
        BusinessId = businessId;
        Reason = reason;
    }
}