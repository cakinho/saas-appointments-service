namespace CoreService.Application.Responses;

public class SlotValidationResponse
{
    /// <summary>
    /// Indica se o slot está disponível
    /// </summary>
    public bool IsAvailable { get; set; }

    /// <summary>
    /// Mensagem explicativa sobre a disponibilidade
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Lista de conflitos encontrados (se houver)
    /// </summary>
    public List<string> Conflicts { get; set; } = new List<string>();

    /// <summary>
    /// Horário de início do slot validado
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Horário de fim do slot validado
    /// </summary>
    public DateTime EndTime { get; set; }
}