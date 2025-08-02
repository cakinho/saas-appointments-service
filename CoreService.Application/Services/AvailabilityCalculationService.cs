using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using System.Globalization;

namespace CoreService.Application.Services;

public class AvailabilityCalculationService : IAvailabilityCalculationService
{
    private readonly IAvailabilityValidationService _validationService;
    private readonly ITimeSlotGeneratorService _timeSlotGeneratorService;

    public AvailabilityCalculationService(
        IAvailabilityValidationService validationService,
        ITimeSlotGeneratorService timeSlotGeneratorService)
    {
        _validationService = validationService;
        _timeSlotGeneratorService = timeSlotGeneratorService;
    }

    public async Task<AvailabilityResponse> CalculateAvailabilityAsync(
        CalculateAvailabilityRequest request, 
        CancellationToken cancellationToken = default)
    {
        // Step 1: Validate the request
        await _validationService.ValidateAsync(request, cancellationToken);

        // Step 2: Normalize the date to handle timezone correctly
        var normalizedDate = NormalizeDate(request.Date);

        // Step 3: Generate available time slots
        var bufferMinutes = request.BufferMinutos ?? 0; // Use 0 as default if not provided
        var availableSlots = await _timeSlotGeneratorService.GenerateAvailableSlotsAsync(
            request.UserId,
            normalizedDate,
            request.Duration,
            bufferMinutes,
            cancellationToken);

        // Step 4: Generate message
        var message = GenerateAvailabilityMessage(normalizedDate);

        // Step 5: Format and return the response
        return new AvailabilityResponse
        {
            AvailableSlots = availableSlots,
            Message = message
        };
    }

    private DateTime NormalizeDate(DateTime date)
    {
        // Normalize to the date only, removing time component
        // This ensures we're working with the correct date regardless of timezone
        return date.Date;
    }

    private string GenerateAvailabilityMessage(DateTime date)
    {
        // Set Portuguese culture for day names
        var culture = new CultureInfo("pt-BR");
        
        // Get day of week in Portuguese
        var dayOfWeek = culture.DateTimeFormat.GetDayName(date.DayOfWeek);
        
        // Capitalize first letter
        dayOfWeek = char.ToUpper(dayOfWeek[0]) + dayOfWeek.Substring(1);
        
        // Format date as dd/MM
        var formattedDate = date.ToString("dd/MM", culture);
        
        return $"Horários disponíveis para {dayOfWeek}, {formattedDate}";
    }
}