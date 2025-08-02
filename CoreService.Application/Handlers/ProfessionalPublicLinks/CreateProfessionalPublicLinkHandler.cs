using CoreService.Application.Common.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalPublicLinks;

public class CreateProfessionalPublicLinkHandler : IRequestHandler<CreateProfessionalPublicLinkRequest, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;

    public CreateProfessionalPublicLinkHandler(IApplicationDbContext context, IUserContextService userContextService)
    {
        _context = context;
        _userContextService = userContextService;
    }

    public async Task<string> Handle(CreateProfessionalPublicLinkRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        // Validar se já existe um link com o mesmo token
        var existingLink = await _context.ProfessionalPublicLinks
            .AnyAsync(ppl => ppl.LinkToken == request.LinkToken, cancellationToken);

        if (existingLink)
            throw new ArgumentException("Já existe um link com este token.");

        var professionalPublicLink = new ProfessionalPublicLink
        {
            User = int.Parse(request.UserId),
            BusinessId = int.Parse(businessId),
            LinkToken = request.LinkToken,
            IsActive = request.IsActive,
            ExpiresAt = request.ExpiresAt,
            MaxUses = request.MaxUses,
            CurrentUses = request.CurrentUses,
            Settings = request.Settings,
            CreatedBy = request.CreatedBy,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _context.AddAsync(professionalPublicLink, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return professionalPublicLink.Id;
    }
}