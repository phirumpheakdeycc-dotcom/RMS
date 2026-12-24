using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.Services;

namespace RestaurantManagement.Controllers;

[PermissionAuthorize("Users")]
public class UsersController : Controller
{
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Roles = await _context.AppRoles
            .Include(r => r.Permissions)
            .Include(r => r.Users)
            .OrderBy(r => r.Id)
            .ToListAsync();

        var users = await _context.AppUsers
            .Include(u => u.Role)
            .OrderBy(u => u.Id)
            .ToListAsync();

        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(string username, string fullName, string password, int roleId)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(password))
        {
            TempData["Error"] = "Username, full name, and password are required.";
            return RedirectToAction(nameof(Index));
        }

        var cleanUsername = username.Trim();
        if (await _context.AppUsers.AnyAsync(u => u.Username == cleanUsername))
        {
            TempData["Error"] = $"Username \"{cleanUsername}\" already exists.";
            return RedirectToAction(nameof(Index));
        }

        var targetRole = await _context.AppRoles.FindAsync(roleId);
        if (targetRole == null)
        {
            TempData["Error"] = "Selected role does not exist.";
            return RedirectToAction(nameof(Index));
        }

        if (targetRole.IsSystem && await _context.AppUsers.AnyAsync(u => u.Role != null && u.Role.IsSystem))
        {
            TempData["Error"] = "Only one Admin user is allowed.";
            return RedirectToAction(nameof(Index));
        }

        _context.AppUsers.Add(new AppUser
        {
            Username = cleanUsername,
            FullName = fullName.Trim(),
            PasswordHash = PasswordHelper.HashPassword(password),
            RoleId = roleId,
            IsActive = true,
            CreatedAt = DateTime.Now
        });
        await _context.SaveChangesAsync();

        await AuditLogger.LogAsync(_context, HttpContext, "Users", "UserCreated", $"Created user \"{cleanUsername}\" ({fullName.Trim()}).");
        TempData["Success"] = $"User \"{cleanUsername}\" created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditUser(int id, string fullName, int roleId, string? newPassword)
    {
        var user = await _context.AppUsers.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            TempData["Error"] = "Full name is required.";
            return RedirectToAction(nameof(Index));
        }

        user.FullName = fullName.Trim();
        var isAdminUser = string.Equals(user.Username, "admin", StringComparison.OrdinalIgnoreCase) || (user.Role?.IsSystem == true);
        if (!isAdminUser)
        {
            var newRole = await _context.AppRoles.FindAsync(roleId);
            if (newRole == null)
            {
                TempData["Error"] = "Selected role does not exist.";
                return RedirectToAction(nameof(Index));
            }
            if (newRole.IsSystem && await _context.AppUsers.AnyAsync(u => u.Id != id && u.Role != null && u.Role.IsSystem))
            {
                TempData["Error"] = "Only one Admin user is allowed.";
                return RedirectToAction(nameof(Index));
            }
            user.RoleId = roleId;
        }
        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            user.PasswordHash = PasswordHelper.HashPassword(newPassword);
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"User \"{user.Username}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserActive(int id)
    {
        var user = await _context.AppUsers.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();

        if (string.Equals(user.Username, "admin", StringComparison.OrdinalIgnoreCase) || (user.Role?.IsSystem == true))
        {
            TempData["Error"] = "The System Admin account cannot be disabled.";
            return RedirectToAction(nameof(Index));
        }

        var currentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(currentIdStr, out var currentId) && currentId == id)
        {
            TempData["Error"] = "You cannot disable your own active account.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"User \"{user.Username}\" {(user.IsActive ? "enabled" : "disabled")}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.AppUsers.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();

        if (string.Equals(user.Username, "admin", StringComparison.OrdinalIgnoreCase) || (user.Role?.IsSystem == true))
        {
            TempData["Error"] = "The System Admin account cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        var currentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(currentIdStr, out var currentId) && currentId == id)
        {
            TempData["Error"] = "You cannot delete your own active account.";
            return RedirectToAction(nameof(Index));
        }

        _context.AppUsers.Remove(user);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"User \"{user.Username}\" deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRole(string name, string? description, string[]? permissions)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Role name is required.";
            return RedirectToAction(nameof(Index));
        }

        var cleanName = name.Trim();
        if (await _context.AppRoles.AnyAsync(r => r.Name == cleanName))
        {
            TempData["Error"] = $"Role \"{cleanName}\" already exists.";
            return RedirectToAction(nameof(Index));
        }

        var validKeys = PermissionCatalog.All.Select(p => p.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var role = new AppRole
        {
            Name = cleanName,
            Description = description?.Trim(),
            IsSystem = false,
            Permissions = (permissions ?? Array.Empty<string>())
                .Where(k => validKeys.Contains(k))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(k => new RolePermission { PermissionKey = k })
                .ToList()
        };

        _context.AppRoles.Add(role);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Role \"{cleanName}\" created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRolePermissions(int roleId, string[]? permissions)
    {
        var role = await _context.AppRoles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Id == roleId);

        if (role == null) return NotFound();

        var validKeys = PermissionCatalog.All.Select(p => p.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var nextKeys = (permissions ?? Array.Empty<string>())
            .Where(k => validKeys.Contains(k))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (role.IsSystem && !nextKeys.Contains("Users", StringComparer.OrdinalIgnoreCase))
        {
            nextKeys.Add("Users");
        }

        _context.RolePermissions.RemoveRange(role.Permissions);
        foreach (var k in nextKeys)
        {
            _context.RolePermissions.Add(new RolePermission
            {
                RoleId = role.Id,
                PermissionKey = k
            });
        }

        await _context.SaveChangesAsync();
        await AuditLogger.LogAsync(_context, HttpContext, "Users", "RolePermissionsUpdated", $"Updated permissions for role \"{role.Name}\" ({nextKeys.Count} permissions).");
        TempData["Success"] = $"Permissions for \"{role.Name}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRole(int id)
    {
        var role = await _context.AppRoles
            .Include(r => r.Users)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (role == null) return NotFound();

        if (role.IsSystem)
        {
            TempData["Error"] = "System Admin role cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        if (role.Users.Any())
        {
            TempData["Error"] = $"Cannot delete \"{role.Name}\" because {role.Users.Count} user(s) are assigned to it.";
            return RedirectToAction(nameof(Index));
        }

        _context.AppRoles.Remove(role);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Role \"{role.Name}\" deleted.";
        return RedirectToAction(nameof(Index));
    }
}
