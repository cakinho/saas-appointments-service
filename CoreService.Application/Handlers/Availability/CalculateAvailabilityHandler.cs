using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using MediatR;

namespace CoreService.Application.Handlers.Availability;

public class CalculateAvailabilityHandler : IRequestHandler<CalculateAvailabilityRequest, AvailabilityResponse>
{
    private readonly IAvailabilityCalculationService _calculationService;
    private readonly IAvailabilityValidationService _validationService;

    public CalculateAvailabilityHandler(
        IAvailabilityCalculationService calculationService,
        IAvailabilityValidationService validationService)
    {
        _calculationService = calculationService;
        _validationService = validationService;
    }

    public async Task<AvailabilityResponse> Handle(CalculateAvailabilityRequest request, CancellationToken cancellationToken)
    {
        try
        {
            // Validar parâmetros de entrada e regras de negócio
            await _validationService.ValidateAsync(request, cancellationToken);

            // Calcular disponibilidade
            var response = await _calculationService.CalculateAvailabilityAsync(request, cancellationToken);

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
            throw new InvalidOperationException("Erro interno ao calcular disponibilidade", ex);
        }
    }
}