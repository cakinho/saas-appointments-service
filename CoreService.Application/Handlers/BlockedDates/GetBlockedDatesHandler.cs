using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.BlockedDates;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.BlockedDates;

public class GetBlockedDatesHandler : IRequestHandler<GetBlockedDatesQuery, List<BlockedDate>>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public GetBlockedDatesHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<List<BlockedDate>> Handle(GetBlockedDatesQuery request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var query = _context.BlockedDates
            .Where(bd => bd.BusinessId == businessId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.UserId))
        {
            query = query.Where(bd => bd.UserId == request.UserId);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(bd => bd.EndDate >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(bd => bd.StartDate <= request.EndDate.Value);
        }

        var blockedDates = await query
            .OrderBy(bd => bd.StartDate)
            .ToListAsync(cancellationToken);

        // Converter UTC para America/Sao_Paulo
        var saoPauloTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        
        foreach (var blockedDate in blockedDates)
        {
            blockedDate.CreatedAt = TimeZoneInfo.ConvertTime(blockedDate.CreatedAt, saoPauloTimeZone);
            blockedDate.UpdatedAt = TimeZoneInfo.ConvertTime(blockedDate.UpdatedAt, saoPauloTimeZone);
        }

        return blockedDates;
    }
}