using CoreService.Application.Interfaces;
using CoreService.Application.Requests;
using CoreService.Application.Responses;
using CoreService.Application.DTOs;
using CoreService.Application.Models;
using System.Globalization;

namespace CoreService.Application.Services;

public class CachedAvailabilityCalculationService : IAvailabilityCalculationService
{
    private readonly IAvailabilityValidationService _validationService;
    private readonly IAvailabilityCacheService _cacheService;
    private readonly ICachedTimeSlotGeneratorService _timeSlotGeneratorService;

    public CachedAvailabilityCalculationService(
        IAvailabilityValidationService validationService,
        IAvailabilityCacheService cacheService,
        ICachedTimeSlotGeneratorService timeSlotGeneratorService)
    {
        _validationService = validationService;
        _cacheService = cacheService;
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

        // Step 3: Get cached availability data
        var availabilityData = await _cacheService.GetCachedAvailabilityDataAsync(
            request.UserId, 
            normalizedDate);

        // Step 4: Generate available time slots using cached data
        var bufferMinutes = request.BufferMinutos ?? 0; // Use 0 as default if not provided
        var availableSlots = await _timeSlotGeneratorService.GenerateAvailableSlotsAsync(
            availabilityData,
            normalizedDate,
            request.Duration,
            bufferMinutes,
            cancellationToken);

        // Step 5: Generate message
        var message = GenerateAvailabilityMessage(normalizedDate);

        // Step 6: Format and return the response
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