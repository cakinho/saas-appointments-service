using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CoreService.API.Attributes;

public class AuthorizeRoleAttribute(params string[] perfis) : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (!user.Identity?.IsAuthenticated ?? false)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var userClaim = user.FindFirst("perfil")?.Value;

        if (userClaim == null)
        {
            context.Result = new ForbidResult();
            return;
        }

        if (!perfis.Contains(userClaim))
        {
            context.Result = new ForbidResult();
        }
    }
}