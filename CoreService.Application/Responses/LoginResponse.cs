namespace CoreService.Application.Responses;

public class LoginResponse
{
    public string Token { get; set; }
    public string UsuarioId { get; set; }
    public string Nome { get; set; }
    public string Perfil { get; set; }
}