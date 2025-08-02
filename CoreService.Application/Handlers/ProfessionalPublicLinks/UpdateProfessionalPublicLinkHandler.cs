using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalPublicLinks;

public class UpdateProfessionalPublicLinkHandler : IRequestHandler<UpdateProfessionalPublicLinkRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public UpdateProfessionalPublicLinkHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<Unit> Handle(UpdateProfessionalPublicLinkRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var professionalPublicLink = await _context.ProfessionalPublicLinks
            .FirstOrDefaultAsync(ppl => ppl.Id == request.Id && ppl.BusinessId.ToString() == businessId, cancellationToken);

        if (professionalPublicLink == null)
            throw new KeyNotFoundException("Link público profissional não encontrado.");

        // Validar se já existe outro link com o mesmo token
        var existingLink = await _context.ProfessionalPublicLinks
            .AnyAsync(ppl => ppl.LinkToken == request.LinkToken && ppl.Id != request.Id, cancellationToken);

        if (existingLink)
            throw new ArgumentException("Já existe um link com este token.");

        professionalPublicLink.User = int.Parse(request.UserId);
        professionalPublicLink.BusinessId = int.Parse(businessId);
        professionalPublicLink.LinkToken = request.LinkToken;
        professionalPublicLink.IsActive = request.IsActive;
        professionalPublicLink.ExpiresAt = request.ExpiresAt;
        professionalPublicLink.MaxUses = request.MaxUses;
        professionalPublicLink.CurrentUses = request.CurrentUses;
        professionalPublicLink.Settings = request.Settings;
        professionalPublicLink.CreatedBy = request.CreatedBy;
        professionalPublicLink.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}