using System.Security.Claims;
using RestaurantManagement.Data;
using RestaurantManagement.Models;

namespace RestaurantManagement.Services;

public static class AuditLogger
{
    public static async Task LogAsync(
        ApplicationDbContext db,
        HttpContext? http,
        string module,
        string action,
        string details,
        string? usernameOverride = null)
    {
        var username = usernameOverride;
        if (string.IsNullOrWhiteSpace(username))
        {
            username = http?.User?.FindFirstValue(ClaimTypes.Name)
                       ?? http?.User?.Identity?.Name
                       ?? "System";
        }

        var ip = http?.Connection?.RemoteIpAddress?.ToString();

        db.SystemLogs.Add(new SystemLog
        {
            Timestamp = DateTime.Now,
            Username = username.Length > 50 ? username[..50] : username,
            Module = module.Length > 40 ? module[..40] : module,
            Action = action.Length > 60 ? action[..60] : action,
            Details = details.Length > 500 ? details[..500] : details,
            IpAddress = ip != null && ip.Length > 50 ? ip[..50] : ip
        });

        await db.SaveChangesAsync();
    }
}
