using CoreService.Application.Common.Interfaces;
using CoreService.Application.Queries.ProfessionalPublicLinks;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalPublicLinks;

public class GetProfessionalPublicLinksHandler : IRequestHandler<GetProfessionalPublicLinksQuery, List<ProfessionalPublicLink>>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public GetProfessionalPublicLinksHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<List<ProfessionalPublicLink>> Handle(GetProfessionalPublicLinksQuery request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var query = _context.ProfessionalPublicLinks
            .Where(ppl => ppl.BusinessId == int.Parse(businessId))
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.UserId))
        {
            query = query.Where(ppl => ppl.User == int.Parse(request.UserId));
        }

        if (!string.IsNullOrEmpty(request.BusinessId))
        {
            query = query.Where(ppl => ppl.BusinessId == int.Parse(request.BusinessId));
        }

        if (!string.IsNullOrEmpty(request.LinkToken))
        {
            query = query.Where(ppl => ppl.LinkToken == request.LinkToken);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(ppl => ppl.IsActive == request.IsActive.Value);
        }

        var professionalPublicLinks = await query
            .OrderBy(ppl => ppl.CreatedAt)
            .ToListAsync(cancellationToken);

        // Converter UTC para America/Sao_Paulo
        var saoPauloTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        
        foreach (var professionalPublicLink in professionalPublicLinks)
        {
            professionalPublicLink.CreatedAt = TimeZoneInfo.ConvertTime(professionalPublicLink.CreatedAt, saoPauloTimeZone);
            professionalPublicLink.UpdatedAt = TimeZoneInfo.ConvertTime(professionalPublicLink.UpdatedAt, saoPauloTimeZone);
            
            if (professionalPublicLink.ExpiresAt.HasValue)
            {
                professionalPublicLink.ExpiresAt = TimeZoneInfo.ConvertTime(professionalPublicLink.ExpiresAt.Value, saoPauloTimeZone);
            }
        }

        return professionalPublicLinks;
    }
}