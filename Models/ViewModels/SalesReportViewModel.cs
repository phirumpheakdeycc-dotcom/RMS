namespace RestaurantManagement.Models.ViewModels;

public class SalesReportViewModel
{
    public string Range { get; set; } = "today";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string CurrencySymbol { get; set; } = "$";

    // Filters & Sort
    public OrderType? OrderTypeFilter { get; set; }
    public string? PaymentMethodFilter { get; set; }
    public int? CategoryIdFilter { get; set; }
    public string SortBy { get; set; } = "qty_desc";
    public List<Category> Categories { get; set; } = new();

    // Summary Metrics
    public decimal GrossRevenue { get; set; }
    public int TotalOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public decimal TaxCollected { get; set; }
    public decimal TotalDiscounts { get; set; }

    // Updated Payment, Service & Refund Info
    public int CashOrdersCount { get; set; }
    public decimal CashRevenue { get; set; }
    public decimal TotalCashChange { get; set; }
    public int KhqrOrdersCount { get; set; }
    public decimal KhqrRevenue { get; set; }
    public int DineInCount { get; set; }
    public int TakeawayCount { get; set; }
    public int CanceledCount { get; set; }
    public decimal RefundedAmount { get; set; }

    public List<TopSellingItemRow> TopSellingItems { get; set; } = new();
    public List<CategoryRevenueRow> CategoryBreakdowns { get; set; } = new();
    public List<CanceledOrderSummaryRow> RecentCanceledOrders { get; set; } = new();
}

public class CanceledOrderSummaryRow
{
    public int OrderId { get; set; }
    public int DailyOrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string CancelNote { get; set; } = string.Empty;
}

public class TopSellingItemRow
{
    public int MenuItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class CategoryRevenueRow
{
    public string CategoryName { get; set; } = string.Empty;
    public int ItemsSold { get; set; }
    public decimal Revenue { get; set; }
    public decimal SharePercent { get; set; }
}
