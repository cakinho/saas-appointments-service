using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalServices;

public class UpdateProfessionalServiceHandler : IRequestHandler<UpdateProfessionalServiceRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;
    private readonly IAvailabilityCacheService _cacheService;

    public UpdateProfessionalServiceHandler(IApplicationDbContext context, IUserContextService userContextService, IAvailabilityCacheService cacheService)
    {
        _context = context;
        _userContextService = userContextService;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(UpdateProfessionalServiceRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var professionalService = await _context.ProfessionalServices
            .FirstOrDefaultAsync(ps => ps.Id == request.Id && ps.BusinessId == businessId, cancellationToken);

        if (professionalService == null)
            throw new KeyNotFoundException("Associação profissional-serviço não encontrada.");

        // Store old userId for cache invalidation
        var oldUserId = professionalService.UserId;

        // Validar se já existe outra associação com os novos dados
        var existingAssociation = await _context.ProfessionalServices
            .AnyAsync(ps => ps.ServiceId == request.ServiceId 
                         && ps.UserId == request.UserId 
                         && ps.BusinessId == businessId
                         && ps.Id != request.Id, 
                      cancellationToken);

        if (existingAssociation)
            throw new ArgumentException("Já existe uma associação entre este profissional e serviço.");

        professionalService.ServiceId = request.ServiceId;
        professionalService.UserId = request.UserId;
        professionalService.BusinessId = request.BusinessId;
        professionalService.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate professional services cache for both old and new user (if different)
        await _cacheService.InvalidateProfessionalServicesAsync(oldUserId);
        if (oldUserId != request.UserId)
        {
            await _cacheService.InvalidateProfessionalServicesAsync(request.UserId);
        }
        
        return Unit.Value;
    }
}