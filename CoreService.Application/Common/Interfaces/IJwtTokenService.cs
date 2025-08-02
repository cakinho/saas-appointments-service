namespace CoreService.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(string usuarioId, string nome, string perfil, string businessId);
}