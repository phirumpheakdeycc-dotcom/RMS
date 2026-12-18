using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models;

public static class PermissionCatalog
{
    public static readonly (string Key, string Label, string Description)[] All =
    [
        ("Dashboard", "Dashboard", "View KPI metrics, charts, and recent orders"),
        ("POS", "POS / New Order", "Create and edit orders on the POS terminal"),
        ("Orders", "Orders", "View order list, details, receipts, pay, and cancel/refund"),
        ("OrderCancel", "Delete / Cancel Order", "Cancel and refund orders"),
        ("Kitchen", "Kitchen & Drink Queue", "Manage Food Kitchen and Drink Prep queues"),
        ("Tables", "Tables", "View floor plan and manage tables & zones"),
        ("Menu", "Menu & Categories", "Manage menu items, categories, and recipes"),
        ("Inventory", "Inventory & Stock", "Manage ingredients, restock, waste, and stock history"),
        ("Reports", "Reports", "View sales, payment, and category reports"),
        ("Settings", "System Settings", "Configure System Interface and System Calculation"),
        ("Users", "Users & Roles", "Manage staff accounts, roles, and permissions"),
        ("Logs", "System Log", "View audit trail of logins, orders, inventory, and settings")
    ];
}

public class AppRole
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Role name is required.")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    public bool IsSystem { get; set; }

    public ICollection<RolePermission> Permissions { get; set; } = new List<RolePermission>();
    public ICollection<AppUser> Users { get; set; } = new List<AppUser>();
}

public class RolePermission
{
    public int Id { get; set; }

    public int RoleId { get; set; }
    public AppRole? Role { get; set; }

    [Required]
    [StringLength(50)]
    public string PermissionKey { get; set; } = string.Empty;
}

public class AppUser
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string PasswordHash { get; set; } = string.Empty;

    public int RoleId { get; set; }
    public AppRole? Role { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
