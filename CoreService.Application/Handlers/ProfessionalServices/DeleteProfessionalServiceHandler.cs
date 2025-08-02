using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoreService.Application.Handlers.ProfessionalServices;

public class DeleteProfessionalServiceHandler : IRequestHandler<DeleteProfessionalServiceRequest, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserContextService _userContextService;
    private readonly IAvailabilityCacheService _cacheService;

    public DeleteProfessionalServiceHandler(IApplicationDbContext context, IUserContextService userContextService, IAvailabilityCacheService cacheService)
    {
        _context = context;
        _userContextService = userContextService;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(DeleteProfessionalServiceRequest request, CancellationToken cancellationToken)
    {
        var businessId = _userContextService.BusinessId;
        if (string.IsNullOrEmpty(businessId))
            throw new UnauthorizedAccessException("BusinessId não encontrado no token do usuário.");

        var professionalService = await _context.ProfessionalServices
            .FirstOrDefaultAsync(ps => ps.Id == request.Id && ps.UserId == request.UserId && ps.BusinessId == businessId, cancellationToken);

        if (professionalService == null)
            throw new ArgumentException("Associação profissional-serviço não encontrada ou não pertence ao usuário.");

        _context.ProfessionalServices.Remove(professionalService);
        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate professional services cache
        await _cacheService.InvalidateProfessionalServicesAsync(request.UserId);
        
        return Unit.Value;
    }
}