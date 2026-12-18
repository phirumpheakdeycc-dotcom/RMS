namespace RestaurantManagement.Models.ViewModels;

public class DashboardViewModel
{
    public string CurrencySymbol { get; set; } = "$";
    public decimal TotalRevenue { get; set; }
    public int TodayOrdersCount { get; set; }
    public decimal TodayRevenue { get; set; }
    public int ActiveOrdersCount { get; set; }
    public int TotalMenuItems { get; set; }
    public int TotalCategories { get; set; }
    public int PendingOrdersCount { get; set; }
    public int PreparingOrdersCount { get; set; }
    public int ReadyOrdersCount { get; set; }
    public int ServedOrdersCount { get; set; }
    public int CanceledOrdersCount { get; set; }
    public int CashOrdersCount { get; set; }
    public int KhqrOrdersCount { get; set; }
    public int DineInOrdersCount { get; set; }
    public int TakeawayOrdersCount { get; set; }
    public List<string> Last7DayLabels { get; set; } = new();
    public List<decimal> Last7DayRevenue { get; set; } = new();
    public List<int> Last7DayOrders { get; set; } = new();
    public List<Order> RecentOrders { get; set; } = new();
}
