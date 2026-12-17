using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models;

public class MenuItemIngredient
{
    public int Id { get; set; }

    [Required]
    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }

    [Required]
    public int InventoryItemId { get; set; }
    public InventoryItem? InventoryItem { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,3)")]
    [Range(0.001, 999999)]
    [Display(Name = "Quantity Required")]
    public decimal QuantityRequired { get; set; }
}
