using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.Models.ViewModels;
using RestaurantManagement.Services;

namespace RestaurantManagement.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    [PermissionAuthorize("Dashboard")]
    public async Task<IActionResult> Index()
    {
        var setting = await _context.AppSettings.AsNoTracking().FirstOrDefaultAsync() ?? new AppSetting();
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        var today = DateTime.Today;
        var dayLabels = new List<string>();
        var dayRevenue = new List<decimal>();
        var dayOrderCounts = new List<int>();

        for (int i = 6; i >= 0; i--)
        {
            var d = today.AddDays(-i);
            var dayOrders = orders
                .Where(o => o.Status != OrderStatus.Canceled && o.OrderDate.Date == d)
                .ToList();

            dayLabels.Add(d.ToString("MMM dd"));
            dayRevenue.Add(dayOrders.Sum(o => o.TotalAmount));
            dayOrderCounts.Add(dayOrders.Count);
        }

        var nonCanceled = orders.Where(o => o.Status != OrderStatus.Canceled).ToList();
        var todayNonCanceled = nonCanceled.Where(o => o.OrderDate.Date == today).ToList();

        var viewModel = new DashboardViewModel
        {
            CurrencySymbol = setting.CurrencySymbol,
            TotalRevenue = nonCanceled.Sum(o => o.TotalAmount),
            TodayOrdersCount = todayNonCanceled.Count,
            TodayRevenue = todayNonCanceled.Sum(o => o.TotalAmount),
            ActiveOrdersCount = orders.Count(o =>
                o.Status == OrderStatus.Pending ||
                o.Status == OrderStatus.Preparing ||
                o.Status == OrderStatus.Ready),
            TotalMenuItems = await _context.MenuItems.CountAsync(),
            TotalCategories = await _context.Categories.CountAsync(),
            PendingOrdersCount = orders.Count(o => o.Status == OrderStatus.Pending),
            PreparingOrdersCount = orders.Count(o => o.Status == OrderStatus.Preparing),
            ReadyOrdersCount = orders.Count(o => o.Status == OrderStatus.Ready),
            ServedOrdersCount = orders.Count(o => o.Status == OrderStatus.Served),
            CanceledOrdersCount = orders.Count(o => o.Status == OrderStatus.Canceled),
            CashOrdersCount = nonCanceled.Count(o => o.PaymentMethod == "Cash"),
            KhqrOrdersCount = nonCanceled.Count(o => o.PaymentMethod == "KHQR"),
            DineInOrdersCount = nonCanceled.Count(o => o.OrderType == OrderType.DineIn),
            TakeawayOrdersCount = nonCanceled.Count(o => o.OrderType == OrderType.Takeaway),
            Last7DayLabels = dayLabels,
            Last7DayRevenue = dayRevenue,
            Last7DayOrders = dayOrderCounts,
            RecentOrders = orders.Take(6).ToList()
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
