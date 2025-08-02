using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalPublicLinks;

public class DeleteProfessionalPublicLinkHandler : IRequestHandler<DeleteProfessionalPublicLinkRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public DeleteProfessionalPublicLinkHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<Unit> Handle(DeleteProfessionalPublicLinkRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var professionalPublicLink = await _context.ProfessionalPublicLinks
            .FirstOrDefaultAsync(ppl => ppl.Id == request.Id && ppl.User == int.Parse(request.UserId) && ppl.BusinessId == int.Parse(businessId), cancellationToken);

        if (professionalPublicLink == null)
            throw new ArgumentException("Link público profissional não encontrado ou não pertence ao usuário.");

        _context.ProfessionalPublicLinks.Remove(professionalPublicLink);
        await _context.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}