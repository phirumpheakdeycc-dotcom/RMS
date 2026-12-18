using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;

namespace RestaurantManagement.Services;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class PermissionAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    public string PermissionKey { get; }

    public PermissionAuthorizeAttribute(string permissionKey)
    {
        PermissionKey = permissionKey;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
            return;
        }

        var userIdStr = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        var db = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
        var appUser = await db.AppUsers
            .AsNoTracking()
            .Include(u => u.Role)
            .ThenInclude(r => r!.Permissions)
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

        if (appUser?.Role == null)
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        var hasPerm = appUser.Role.Permissions.Any(p =>
            string.Equals(p.PermissionKey, PermissionKey, StringComparison.OrdinalIgnoreCase));

        if (!hasPerm)
        {
            context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
        }
    }
}
