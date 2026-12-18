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

    [Required]
    [StringLength(30)]
    public string SeasonTheme { get; set; } = "none"; // none, christmas, khmer_new_year, lunar_new_year, halloween, valentine

    [Required]
    [StringLength(15)]
    public string CallVoiceGender { get; set; } = "woman"; // woman, man

    [Required]
    [StringLength(15)]
    public string CallVoiceLanguage { get; set; } = "en-US"; // en-US, km-KH, zh-CN, fr-FR

    // System Calculation
    [Required]
    [StringLength(80)]
    public string RestaurantName { get; set; } = "BistroPOS";

    [StringLength(300)]
    public string? LogoUrl { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    [Range(0, 100)]
    public decimal TaxRatePercent { get; set; } = 10.00m;

    [Column(TypeName = "decimal(5,2)")]
    [Range(0, 100)]
    public decimal ServiceChargePercent { get; set; } = 0.00m;

    [Required]
    [StringLength(10)]
    public string CurrencySymbol { get; set; } = "$";

    [Column(TypeName = "decimal(18,4)")]
    [Range(0.0001, 1000000)]
    public decimal ExchangeRate { get; set; } = 1.0000m;

    [Required]
    [StringLength(5)]
    public string OrderNumberResetTime { get; set; } = "00:00"; // HH:mm daily reset

    public DateTime? OrderNumberResetAt { get; set; }

    [Required]
    [StringLength(20)]
    public string RoundingMode { get; set; } = "none"; // none, nearest_005, nearest_1

    public string FormatMoney(decimal baseUsdAmount)
    {
        var rate = ExchangeRate > 0m ? ExchangeRate : 1m;
        var converted = baseUsdAmount * rate;
        if (CurrencySymbol == "៛")
        {
            return $"{Math.Round(converted, 0, MidpointRounding.AwayFromZero):N0}៛";
        }
        return $"{CurrencySymbol}{converted:N2}";
    }
}
