using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models;

public class SystemLog
{
    public int Id { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.Now;

    [Required]
    [StringLength(50)]
    public string Username { get; set; } = "System";

    [Required]
    [StringLength(40)]
    public string Module { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Details { get; set; } = string.Empty;

    [StringLength(50)]
    public string? IpAddress { get; set; }
}
