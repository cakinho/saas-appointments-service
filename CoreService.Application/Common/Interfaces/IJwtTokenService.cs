using CoreService.Domain.Enumerations;

namespace CoreService.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(string usuarioId, string nome, UserRules perfil, string businessId);
}