using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters;

/// <summary>بررسی مجوز از روی Claimهای JWT (بدون رفتن به دیتابیس). Admin همه‌چیز را دارد.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class HasPermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly int _code;
    public HasPermissionAttribute(int code) => _code = code;

    public void OnAuthorization(AuthorizationFilterContext ctx)
    {
        var u = ctx.HttpContext.User;
        if (u.Identity?.IsAuthenticated != true) { ctx.Result = new UnauthorizedResult(); return; }
        if (u.IsInRole("Admin")) return;
        if (!u.HasClaim("Claim", _code.ToString())) ctx.Result = new ForbidResult();
    }
}
