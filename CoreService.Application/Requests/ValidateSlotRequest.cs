using MediatR;
using CoreService.Application.Responses;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace CoreService.Application.Requests;

public class ValidateSlotRequest : IRequest<SlotValidationResponse>
{
    /// <summary>
    /// ID do usuário/profissional
    /// </summary>
    /// <example>123</example>
    [Required(ErrorMessage = "UserId é obrigatório")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// ID do serviço
    /// </summary>
    /// <example>service-456</example>
    [Required(ErrorMessage = "ServiceId é obrigatório")]
    public string ServiceId { get; set; } = string.Empty;

    /// <summary>
    /// Horário de início do slot a ser validado
    /// </summary>
    /// <example>2025-07-30T10:00:00Z</example>
    [Required(ErrorMessage = "StartTime é obrigatório")]
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Duração do serviço em minutos
    /// </summary>
    /// <example>60</example>
    [Range(1, 1440, ErrorMessage = "Duration deve ser entre 1 e 1440 minutos (24 horas)")]
    [DefaultValue(60)]
    public int Duration { get; set; } = 60;

    /// <summary>
    /// Tempo de buffer em minutos entre agendamentos (opcional)
    /// </summary>
    /// <example>15</example>
    [Range(0, 240, ErrorMessage = "BufferMinutos deve ser entre 0 e 240 minutos (4 horas)")]
    [DefaultValue(0)]
    public int? BufferMinutos { get; set; } = null;
}