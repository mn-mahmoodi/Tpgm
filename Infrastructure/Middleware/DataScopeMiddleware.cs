using Application.Interfaces.Common;
using Core.Security;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Middleware;

/// <summary>
/// بعد از UseAuthorization قرار می‌گیرد. واحدهای مجاز کاربر را محاسبه و در IDataScope می‌گذارد؛
/// فیلترهای سراسری AppDbContext از آن استفاده می‌کنند. هدر X-Selected-Org-Unit هم اعتبارسنجی می‌شود.
/// </summary>
public sealed class DataScopeMiddleware
{
    private readonly RequestDelegate _next;
    public DataScopeMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx, IDataScope scope, AppDbContext db, ICurrentUserService user)
    {
        if (user.IsAuthenticated && user.UserId > 0)
        {
            var seesAll = user.IsAdmin || (user.Permissions?.Contains(Permissions.ViewAll.ToString()) ?? false);
            if (!seesAll)
            {
                var now = DateTime.UtcNow;
                var direct = await db.UserOrganizationUnits.AsNoTracking()
                    .Where(m => m.UserId == user.UserId
                                && (m.FromDate == null || m.FromDate <= now)
                                && (m.ToDate == null || m.ToDate >= now))
                    .Select(m => m.OrganizationUnitId).ToListAsync();

                if (ctx.Request.Headers.TryGetValue("X-Selected-Org-Unit", out var h)
                    && int.TryParse(h.ToString(), out var sel) && sel > 0 && !direct.Contains(sel))
                {
                    ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return;
                }

                var units = await db.OrganizationUnits.AsNoTracking()
                    .Select(u => new { u.Id, u.Path }).ToListAsync();
                // Path ریشه‌ی seed ("/") را نادیده می‌گیریم تا همه‌چیز دیده نشود
                var prefixes = units.Where(u => direct.Contains(u.Id) && u.Path.Length > 1).Select(u => u.Path).ToList();
                var visible = units
                    .Where(u => direct.Contains(u.Id) || prefixes.Any(p => u.Path.StartsWith(p, StringComparison.Ordinal)))
                    .Select(u => u.Id);

                scope.Set(false, visible, direct);
            }
        }
        await _next(ctx);
    }
}
