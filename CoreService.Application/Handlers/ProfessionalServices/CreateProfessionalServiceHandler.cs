using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalServices;

public class CreateProfessionalServiceHandler : IRequestHandler<CreateProfessionalServiceRequest, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;
    private readonly IAvailabilityCacheService _cacheService;

    public CreateProfessionalServiceHandler(IApplicationDbContext context, IUserContextService userContextService, IAvailabilityCacheService cacheService)
    {
        _context = context;
        _userContextService = userContextService;
        _cacheService = cacheService;
    }

    public async Task<string> Handle(CreateProfessionalServiceRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        // Validar se já existe a associação
        var existingAssociation = await _context.ProfessionalServices
            .AnyAsync(ps => ps.ServiceId == request.ServiceId 
                         && ps.UserId == request.UserId 
                         && ps.BusinessId == businessId, 
                      cancellationToken);

        if (existingAssociation)
            throw new ArgumentException("Já existe uma associação entre este profissional e serviço.");

        var professionalService = new ProfessionalService
        {
            ServiceId = request.ServiceId,
            UserId = request.UserId,
            BusinessId = businessId,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await _context.AddAsync(professionalService, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate professional services cache
        await _cacheService.InvalidateProfessionalServicesAsync(request.UserId);

        return professionalService.Id;
    }
}