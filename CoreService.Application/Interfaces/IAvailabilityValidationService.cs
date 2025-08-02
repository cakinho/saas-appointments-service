using CoreService.Application.Requests;

namespace CoreService.Application.Interfaces;

public interface IAvailabilityValidationService
{
    Task ValidateAsync(CalculateAvailabilityRequest request, CancellationToken cancellationToken = default);
}