using CoreService.Application.Requests;
using CoreService.Application.Responses;

namespace CoreService.Application.Interfaces;

public interface IAvailabilityCalculationService
{
    Task<AvailabilityResponse> CalculateAvailabilityAsync(
        CalculateAvailabilityRequest request, 
        CancellationToken cancellationToken = default);
}