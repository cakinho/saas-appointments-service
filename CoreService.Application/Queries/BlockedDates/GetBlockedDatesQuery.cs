using MediatR;

namespace CoreService.Application.Queries.BlockedDates;

public class GetBlockedDatesQuery : IRequest<List<CoreService.Domain.Entities.BlockedDate>>
{
    public string? UserId { get; set; }
    public string? BusinessId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}