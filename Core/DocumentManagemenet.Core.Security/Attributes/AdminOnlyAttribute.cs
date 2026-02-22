using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

using DocumentManagemenet.Core.Security.Cache.Abractions;
using DocumentManagemenet.Core.Security.Interfaces;
using DocumentManagemenet.Core.Security.Other;

namespace DocumentManagemenet.Core.Security.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AdminOnlyAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        var services = httpContext.RequestServices;

        var tokenValidator = services.GetRequiredService<ITokenValidationService>();
        var sessionCache = services.GetRequiredService<ITokenSessionCache>();

        // 1️⃣ Token validation
        var validationResult = await tokenValidator.ValidateToken(httpContext.Request);
        if (!string.IsNullOrEmpty(validationResult))
        {
            context.Result = new UnauthorizedObjectResult(validationResult);
            return;
        }

        // 2️⃣ Token resolve
        var accessToken = tokenValidator.GetCurrentToken(httpContext.Request);
        if (string.IsNullOrEmpty(accessToken))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        // 3️⃣ Session resolve (OPAQUE AUTHORITY)
        var session = await sessionCache.GetByAccessTokenAsync(accessToken);
        if (session is null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        // 4️⃣ ROLE CHECK
        if (!Enum.TryParse<UserRoleEnum>(session.UserRoleData, out var role) ||
            (role != UserRoleEnum.Admin))
        {
            context.Result = new ForbidResult();
            return;
        }
    }
}