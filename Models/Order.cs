using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models;

public class Order
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(100, ErrorMessage = "Customer name cannot exceed 100 characters.")]
    [Display(Name = "Customer Name")]
    public string CustomerName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [Display(Name = "Customer Email")]
    public string? CustomerEmail { get; set; }

    [Required]
    [Display(Name = "Order Type")]
    public OrderType OrderType { get; set; } = OrderType.DineIn;

    [Required(ErrorMessage = "Table or rider info is required.")]
    [StringLength(60, ErrorMessage = "Table or rider info cannot exceed 60 characters.")]
    [Display(Name = "Table / Rider")]
    public string TableOrRider { get; set; } = string.Empty;

    [Display(Name = "Dining Table")]
    public int? DiningTableId { get; set; }

    public DiningTable? DiningTable { get; set; }

    [Required]
    public OrderPriority Priority { get; set; } = OrderPriority.Medium;

    [Required]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Display(Name = "Order Date")]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Display(Name = "Order #")]
    public int DailyOrderNumber { get; set; }

    public bool IsPaid { get; set; }

    [StringLength(30)]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = "Cash";

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.00, 999999.99)]
    public decimal CashReceived { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.00, 999999.99)]
    public decimal ChangeAmount { get; set; }

    [StringLength(300)]
    public string? CancelNote { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.00, 999999.99)]
    [DataType(DataType.Currency)]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    [Range(0.00, 100.00, ErrorMessage = "Discount must be between 0% and 100%.")]
    [Display(Name = "Discount (%)")]
    public decimal DiscountPercent { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.00, 999999.99)]
    [DataType(DataType.Currency)]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.00, 999999.99)]
    [DataType(DataType.Currency)]
    [Display(Name = "Tax (10%)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.00, 999999.99, ErrorMessage = "Total amount must be non-negative.")]
    [DataType(DataType.Currency)]
    [Display(Name = "Total Amount")]
    public decimal TotalAmount { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
