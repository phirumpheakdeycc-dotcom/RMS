using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models;

public enum OrderItemStatus
{
    Pending = 0,
    Ready = 1,
    Served = 2,
    Preparing = 3
}

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    [Required(ErrorMessage = "Please select a menu item.")]
    [Display(Name = "Menu Item")]
    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 9999.99, ErrorMessage = "Unit price must be positive.")]
    [DataType(DataType.Currency)]
    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    public OrderItemStatus ItemStatus { get; set; } = OrderItemStatus.Pending;

    [NotMapped]
    public decimal LineTotal => Quantity * UnitPrice;
}
