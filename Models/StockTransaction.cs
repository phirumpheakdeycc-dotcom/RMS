using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models;

public class StockTransaction
{
    public int Id { get; set; }

    [Required]
    public int InventoryItemId { get; set; }
    public InventoryItem? InventoryItem { get; set; }

    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    [Required]
    [StringLength(40)]
    [Display(Name = "Type")]
    public string TransactionType { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,3)")]
    [Display(Name = "Quantity Changed")]
    public decimal QuantityChanged { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [StringLength(300)]
    public string? Notes { get; set; }
}
