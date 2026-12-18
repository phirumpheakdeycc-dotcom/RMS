using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models.ViewModels;

public class OrderItemInputViewModel
{
    [Required(ErrorMessage = "Please select a menu item.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid menu item.")]
    public int MenuItemId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
    public int Quantity { get; set; } = 1;
}

public class OrderFormViewModel
{
    public int Id { get; set; }

    [StringLength(100, ErrorMessage = "Customer name cannot exceed 100 characters.")]
    [Display(Name = "Customer Name")]
    public string? CustomerName { get; set; }

    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [Display(Name = "Customer Email")]
    public string? CustomerEmail { get; set; }

    [Required]
    [Display(Name = "Order Type")]
    public OrderType OrderType { get; set; } = OrderType.DineIn;

    [Display(Name = "Dining Table")]
    public int? DiningTableId { get; set; }

    [StringLength(60, ErrorMessage = "Table or rider info cannot exceed 60 characters.")]
    [Display(Name = "Delivery Name")]
    public string? TableOrRider { get; set; }

    [Required]
    public OrderPriority Priority { get; set; } = OrderPriority.Medium;

    [Required]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Range(0.00, 100.00, ErrorMessage = "Discount must be between 0% and 100%.")]
    [Display(Name = "Discount (%)")]
    public decimal DiscountPercent { get; set; }

    [StringLength(30)]
    public string PaymentMethod { get; set; } = "Cash";

    [Range(0.00, 999999.99)]
    public decimal CashReceived { get; set; }

    public List<OrderItemInputViewModel> Items { get; set; } = new();

    public List<MenuItem> AvailableMenuItems { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<DiningTable> AvailableTables { get; set; } = new();
}

public class OrderListViewModel
{
    public List<Order> Orders { get; set; } = new();
    public OrderStatus? StatusFilter { get; set; }
    public OrderType? OrderTypeFilter { get; set; }
    public string? PaymentMethodFilter { get; set; }
    public string SortBy { get; set; } = "newest";
    public string? SearchTerm { get; set; }
    public string ViewMode { get; set; } = "cards";
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public int TotalAllCount { get; set; }
    public Dictionary<OrderStatus, int> StatusCounts { get; set; } = new();
}
