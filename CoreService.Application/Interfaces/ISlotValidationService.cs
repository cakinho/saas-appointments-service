using CoreService.Application.Requests;
using CoreService.Application.Responses;

namespace CoreService.Application.Interfaces;

public interface ISlotValidationService
{
    Task<SlotValidationResponse> ValidateSlotAsync(
        ValidateSlotRequest request,
        CancellationToken cancellationToken = default);
}