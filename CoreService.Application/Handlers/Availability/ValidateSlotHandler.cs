using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using MediatR;

namespace CoreService.Application.Handlers.Availability;

public class ValidateSlotHandler : IRequestHandler<ValidateSlotRequest, SlotValidationResponse>
{
    private readonly ISlotValidationService _slotValidationService;

    public ValidateSlotHandler(ISlotValidationService slotValidationService)
    {
        _slotValidationService = slotValidationService;
    }

    public async Task<SlotValidationResponse> Handle(ValidateSlotRequest request, CancellationToken cancellationToken)
    {
        try
        {
            // Validate the slot using the slot validation service
            var response = await _slotValidationService.ValidateSlotAsync(request, cancellationToken);

            return response;
        }
        catch (ArgumentException)
        {
            // Re-throw ArgumentException para mapeamento como 400 Bad Request
            throw;
        }
        catch (KeyNotFoundException)
        {
            // Re-throw KeyNotFoundException para mapeamento como 404 Not Found
            throw;
        }
        catch (InvalidOperationException ex)
        {
            // Mapear InvalidOperationException para ArgumentException (422 Unprocessable Entity)
            throw new ArgumentException(ex.Message, ex);
        }
        catch (Exception ex)
        {
            // Log da exceção não esperada e re-throw como erro interno
            throw new InvalidOperationException("Erro interno ao validar slot", ex);
        }
    }
}