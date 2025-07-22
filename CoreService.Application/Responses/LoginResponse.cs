namespace CoreService.Application.Responses;

public class LoginResponse
{
    public string Token { get; set; }
    public string UsuarioId { get; set; }
    public string Nome { get; set; }
    public required string Perfil { get; set; }

}