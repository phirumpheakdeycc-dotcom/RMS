using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models;

public class InventoryItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingredient name is required.")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = "pcs";

    [Column(TypeName = "decimal(18,3)")]
    [Range(0, 999999999)]
    [Display(Name = "Current Stock")]
    public decimal CurrentStock { get; set; }

    [Column(TypeName = "decimal(18,3)")]
    [Range(0, 999999999)]
    [Display(Name = "Par Level")]
    public decimal ParLevel { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 999999)]
    [Display(Name = "Unit Cost")]
    public decimal UnitCost { get; set; }

    [Display(Name = "Last Updated")]
    public DateTime LastUpdated { get; set; } = DateTime.Now;

    public ICollection<MenuItemIngredient> MenuItemIngredients { get; set; } = new List<MenuItemIngredient>();
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
}
