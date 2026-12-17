using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models;

public enum TableStatus
{
    Available = 0,
    Occupied = 1,
    Reserved = 2
}

public class DiningTable
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Table number is required.")]
    [StringLength(20)]
    [Display(Name = "Table Number")]
    public string TableNumber { get; set; } = string.Empty;

    [Range(1, 20)]
    public int Seats { get; set; } = 4;

    [Required]
    [StringLength(40)]
    public string Zone { get; set; } = "Main Hall";

    [Required]
    public TableStatus Status { get; set; } = TableStatus.Available;

    [Display(Name = "Active Order")]
    public int? ActiveOrderId { get; set; }

    public Order? ActiveOrder { get; set; }
}
