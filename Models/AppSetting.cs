using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models;

public class AppSetting
{
    public int Id { get; set; }

    // System Interface
    [Required]
    [StringLength(10)]
    public string Language { get; set; } = "en"; // en, km, zh, fr

    [Required]
    [StringLength(10)]
    public string ThemeMode { get; set; } = "light"; // light, dark

    [Required]
    [StringLength(20)]
    public string AccentColor { get; set; } = "#18181B";

    [Required]
    [StringLength(20)]
    public string UiDensity { get; set; } = "comfortable"; // comfortable, compact

    public bool ShowDishImages { get; set; } = true;

    // System Calculation
    [Required]
    [StringLength(80)]
    public string RestaurantName { get; set; } = "BistroPOS";

    [Column(TypeName = "decimal(5,2)")]
    [Range(0, 100)]
    public decimal TaxRatePercent { get; set; } = 10.00m;

    [Column(TypeName = "decimal(5,2)")]
    [Range(0, 100)]
    public decimal ServiceChargePercent { get; set; } = 0.00m;

    [Required]
    [StringLength(10)]
    public string CurrencySymbol { get; set; } = "$";

    [Required]
    [StringLength(5)]
    public string OrderNumberResetTime { get; set; } = "00:00"; // HH:mm daily reset

    [Required]
    [StringLength(20)]
    public string RoundingMode { get; set; } = "none"; // none, nearest_005, nearest_1
}
