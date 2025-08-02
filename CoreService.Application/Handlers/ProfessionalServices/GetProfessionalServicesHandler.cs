using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.ProfessionalServices;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalServices;

public class GetProfessionalServicesHandler : IRequestHandler<GetProfessionalServicesQuery, List<ProfessionalService>>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public GetProfessionalServicesHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<List<ProfessionalService>> Handle(GetProfessionalServicesQuery request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var query = _context.ProfessionalServices
            .Where(ps => ps.BusinessId == businessId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.UserId))
        {
            query = query.Where(ps => ps.UserId == request.UserId);
        }

        if (!string.IsNullOrEmpty(request.ServiceId))
        {
            query = query.Where(ps => ps.ServiceId == request.ServiceId);
        }

        if (!string.IsNullOrEmpty(request.BusinessId))
        {
            query = query.Where(ps => ps.BusinessId == request.BusinessId);
        }

        var professionalServices = await query
            .OrderBy(ps => ps.CreatedAt)
            .ToListAsync(cancellationToken);

        // Converter UTC para America/Sao_Paulo
        var saoPauloTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        
        foreach (var professionalService in professionalServices)
        {
            professionalService.CreatedAt = TimeZoneInfo.ConvertTime(professionalService.CreatedAt, saoPauloTimeZone);
            professionalService.UpdatedAt = TimeZoneInfo.ConvertTime(professionalService.UpdatedAt, saoPauloTimeZone);
        }

        return professionalServices;
    }
}