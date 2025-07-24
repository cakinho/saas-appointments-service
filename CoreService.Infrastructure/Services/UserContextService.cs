using CoreService.Application.Common.Interfaces;
using CoreService.Domain.Enumerations;
using Microsoft.AspNetCore.Http;

namespace CoreService.Infrastructure.Services;

public class UserContextService : IUserContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string UsuarioId => _httpContextAccessor.HttpContext?.User?.FindFirst("usuarioId")?.Value;

    public string BarbeiroId => _httpContextAccessor.HttpContext?.User?.FindFirst("barbeiroId")?.Value;

    public string BusinessId => _httpContextAccessor.HttpContext?.User?.FindFirst("businessId")?.Value;

    public UserRules UserRules
    {
        get
        {
            var perfilClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("perfil")?.Value;
            return Enum.TryParse(perfilClaim, out UserRules perfil) ? perfil : UserRules.User;
        }
    }

    public bool IsAdmin => UserRules == UserRules.AdminUser;
}
