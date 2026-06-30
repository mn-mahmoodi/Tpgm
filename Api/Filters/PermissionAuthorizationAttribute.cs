using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Filters
{
    /// <summary>
    /// Authorization attribute that checks if user has a specific system claim
    /// Usage: [PermissionRequired(ClaimCode = 1001)] or [PermissionRequired(ClaimName = "ViewUsers")]
    /// </summary>
    public class PermissionRequiredAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public int? ClaimCode { get; set; }
        public string? ClaimName { get; set; }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (ClaimCode == null && string.IsNullOrEmpty(ClaimName))
            {
                context.Result = new StatusCodeResult(500);
                return;
            }

            var user = context.HttpContext.User;
            var userIdClaim = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var permissionService = context.HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            bool hasClaim;

            if (ClaimCode.HasValue)
            {
                hasClaim = await permissionService.UserHasClaimAsync(userId, ClaimCode.Value);
            }
            else
            {
                hasClaim = await permissionService.UserHasClaimAsync(userId, ClaimName!);
            }

            if (!hasClaim)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}

