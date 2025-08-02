using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.ProfessionalAvailabilityRules;
using CoreService.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalAvailabilityRules;

public class GetProfessionalAvailabilityRulesHandler : IRequestHandler<GetProfessionalAvailabilityRulesQuery, List<ProfessionalAvailabilityRuleResponseDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public GetProfessionalAvailabilityRulesHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<List<ProfessionalAvailabilityRuleResponseDto>> Handle(GetProfessionalAvailabilityRulesQuery request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var query = _context.ProfessionalAvailabilityRules
            .Include(par => par.AvailabilityBreaks)
            .Where(par => par.BusinessId == businessId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.UserId))
        {
            query = query.Where(par => par.UserId == request.UserId);
        }

        if (!string.IsNullOrEmpty(request.BusinessId))
        {
            query = query.Where(par => par.BusinessId == request.BusinessId);
        }

        if (request.DayOfWeek.HasValue)
        {
            query = query.Where(par => par.DayOfWeek == request.DayOfWeek.Value);
        }

        var rules = await query
            .OrderBy(par => par.DayOfWeek)
            .ThenBy(par => par.StartTime)
            .ToListAsync(cancellationToken);

        // Mapear para DTO organizado
        return rules.Select(rule => new ProfessionalAvailabilityRuleResponseDto
        {
            Id = rule.Id,
            UserId = rule.UserId,
            BusinessId = rule.BusinessId,
            DayOfWeek = rule.DayOfWeek,
            StartTime = rule.StartTime.ToString(@"HH\:mm"),
            EndTime = rule.EndTime.ToString(@"HH\:mm"),
            Timezone = rule.Timezone,
            MinimumNoticeHours = rule.MinimumNoticeHours,
            CreatedAt = rule.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"),
            UpdatedAt = rule.UpdatedAt.ToString("dd/MM/yyyy HH:mm:ss"),
            Breaks = rule.AvailabilityBreaks
                .OrderBy(b => b.BreakStartTime)
                .Select(b => new AvailabilityBreakResponseDto
                {
                    BreakStartTime = b.BreakStartTime.ToString(@"HH\:mm"),
                    BreakEndTime = b.BreakEndTime.ToString(@"HH\:mm")
                }).ToList()
        }).ToList();
    }
}