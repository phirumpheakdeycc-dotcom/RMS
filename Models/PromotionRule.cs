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

    [StringLength(500)]
    public string? TargetCategoryIds { get; set; }

    [StringLength(1000)]
    public string? TargetMenuItemIds { get; set; }

    [NotMapped]
    public List<int> ParsedCategoryIds =>
        !string.IsNullOrWhiteSpace(TargetCategoryIds)
            ? TargetCategoryIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s, out var id) ? id : 0).Where(id => id > 0).ToList()
            : (TargetCategoryId.HasValue ? new List<int> { TargetCategoryId.Value } : new List<int>());

    [NotMapped]
    public List<int> ParsedMenuItemIds =>
        !string.IsNullOrWhiteSpace(TargetMenuItemIds)
            ? TargetMenuItemIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s, out var id) ? id : 0).Where(id => id > 0).ToList()
            : (TargetMenuItemId.HasValue ? new List<int> { TargetMenuItemId.Value } : new List<int>());

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 99999)]
    public decimal DiscountValue { get; set; }

    [Range(1, 100)]
    public int BuyQuantity { get; set; } = 2;

    [Range(1, 100)]
    public int FreeQuantity { get; set; } = 1;

    public bool IsActive { get; set; } = true;
}
