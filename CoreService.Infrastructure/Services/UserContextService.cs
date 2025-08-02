using CoreService.Application.Common.Interfaces;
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

    public string UserRules => _httpContextAccessor.HttpContext?.User?.FindFirst("perfil")?.Value ?? "User";

    public bool IsAdmin => UserRules == "AdminUser";
}
