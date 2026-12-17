using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models;

public class PromotionRule
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Promotion name is required.")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string RuleType { get; set; } = "PercentDiscount"; // PercentDiscount, FixedDiscount, BuyXGetYFree

    [Required]
    [StringLength(20)]
    public string TargetType { get; set; } = "All"; // All, Category, MenuItem

    public int? TargetCategoryId { get; set; }
    public Category? TargetCategory { get; set; }

    public int? TargetMenuItemId { get; set; }
    public MenuItem? TargetMenuItem { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 99999)]
    public decimal DiscountValue { get; set; }

    [Range(1, 100)]
    public int BuyQuantity { get; set; } = 2;

    [Range(1, 100)]
    public int FreeQuantity { get; set; } = 1;

    public bool IsActive { get; set; } = true;
}
