using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.Models.ViewModels;

namespace RestaurantManagement.Controllers;

[RestaurantManagement.Services.PermissionAuthorize("Reports")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string range = "today",
        DateTime? fromDate = null,
        DateTime? toDate = null,
        OrderType? orderType = null,
        string? paymentMethod = null,
        int? categoryId = null,
        string sortBy = "qty_desc")
    {
        var now = DateTime.Now;
        var today = now.Date;

        DateTime startDate;
        DateTime endDate;
        string normalizedRange;

        if (fromDate.HasValue || toDate.HasValue)
        {
            startDate = (fromDate ?? today).Date;
            endDate = (toDate ?? today).Date.AddDays(1).AddTicks(-1);
            if (endDate < startDate) endDate = startDate.AddDays(1).AddTicks(-1);
            normalizedRange = "custom";
        }
        else
        {
            normalizedRange = range.ToLowerInvariant() switch
            {
                "7days" => "7days",
                "month" => "month",
                _ => "today"
            };
            startDate = normalizedRange switch
            {
                "7days" => today.AddDays(-6),
                "month" => new DateTime(today.Year, today.Month, 1),
                _ => today
            };
            endDate = now;
        }

        var setting = await _context.AppSettings.AsNoTracking().FirstOrDefaultAsync() ?? new AppSetting();
        var categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync();

        var baseQuery = _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .ThenInclude(m => m!.Category)
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate);

        if (orderType.HasValue)
        {
            baseQuery = baseQuery.Where(o => o.OrderType == orderType.Value);
        }

        if (!string.IsNullOrWhiteSpace(paymentMethod))
        {
            baseQuery = baseQuery.Where(o => o.PaymentMethod == paymentMethod);
        }

        var allPeriodOrders = await baseQuery.ToListAsync();

        var activeOrders = allPeriodOrders.Where(o => o.Status != OrderStatus.Canceled).ToList();
        var canceledOrders = allPeriodOrders
            .Where(o => o.Status == OrderStatus.Canceled)
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        var totalOrders = activeOrders.Count;
        var grossRevenue = activeOrders.Sum(o => o.TotalAmount);
        var taxCollected = activeOrders.Sum(o => o.TaxAmount);
        var totalDiscounts = activeOrders.Sum(o => o.DiscountAmount);
        var avgOrderValue = totalOrders > 0 ? grossRevenue / totalOrders : 0m;

        var cashOrders = activeOrders.Where(o => o.PaymentMethod == "Cash").ToList();
        var khqrOrders = activeOrders.Where(o => o.PaymentMethod == "KHQR").ToList();

        var allItems = activeOrders.SelectMany(o => o.OrderItems).AsEnumerable();
        if (categoryId.HasValue)
        {
            allItems = allItems.Where(oi => oi.MenuItem != null && oi.MenuItem.CategoryId == categoryId.Value);
        }
        var filteredItems = allItems.ToList();

        var groupedTop = filteredItems
            .GroupBy(oi => new
            {
                oi.MenuItemId,
                Name = oi.MenuItem?.Name ?? $"Item #{oi.MenuItemId}",
                Category = oi.MenuItem?.Category?.Name ?? "Uncategorized"
            })
            .Select(g => new TopSellingItemRow
            {
                MenuItemId = g.Key.MenuItemId,
                ItemName = g.Key.Name,
                CategoryName = g.Key.Category,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.Quantity * x.UnitPrice)
            });

        groupedTop = sortBy switch
        {
            "rev_desc" => groupedTop.OrderByDescending(x => x.Revenue).ThenByDescending(x => x.QuantitySold),
            "rev_asc" => groupedTop.OrderBy(x => x.Revenue).ThenBy(x => x.QuantitySold),
            "name_asc" => groupedTop.OrderBy(x => x.ItemName),
            _ => groupedTop.OrderByDescending(x => x.QuantitySold).ThenByDescending(x => x.Revenue)
        };

        var topSelling = groupedTop.Take(15).ToList();

        var totalItemRevenue = filteredItems.Sum(x => x.Quantity * x.UnitPrice);

        var groupedCats = filteredItems
            .GroupBy(oi => oi.MenuItem?.Category?.Name ?? "Uncategorized")
            .Select(g =>
            {
                var rev = g.Sum(x => x.Quantity * x.UnitPrice);
                return new CategoryRevenueRow
                {
                    CategoryName = g.Key,
                    ItemsSold = g.Sum(x => x.Quantity),
                    Revenue = rev,
                    SharePercent = totalItemRevenue > 0 ? Math.Round((rev / totalItemRevenue) * 100m, 1) : 0m
                };
            });

        groupedCats = sortBy switch
        {
            "rev_asc" => groupedCats.OrderBy(x => x.Revenue),
            "name_asc" => groupedCats.OrderBy(x => x.CategoryName),
            "qty_desc" => groupedCats.OrderByDescending(x => x.ItemsSold).ThenByDescending(x => x.Revenue),
            _ => groupedCats.OrderByDescending(x => x.Revenue)
        };

        var viewModel = new SalesReportViewModel
        {
            Range = normalizedRange,
            StartDate = startDate,
            EndDate = endDate,
            CurrencySymbol = setting.CurrencySymbol,
            OrderTypeFilter = orderType,
            PaymentMethodFilter = paymentMethod,
            CategoryIdFilter = categoryId,
            SortBy = sortBy,
            Categories = categories,
            GrossRevenue = grossRevenue,
            TotalOrders = totalOrders,
            AverageOrderValue = avgOrderValue,
            TaxCollected = taxCollected,
            TotalDiscounts = totalDiscounts,
            CashOrdersCount = cashOrders.Count,
            CashRevenue = cashOrders.Sum(o => o.TotalAmount),
            TotalCashChange = cashOrders.Sum(o => o.ChangeAmount),
            KhqrOrdersCount = khqrOrders.Count,
            KhqrRevenue = khqrOrders.Sum(o => o.TotalAmount),
            DineInCount = activeOrders.Count(o => o.OrderType == OrderType.DineIn),
            TakeawayCount = activeOrders.Count(o => o.OrderType == OrderType.Takeaway),
            CanceledCount = canceledOrders.Count,
            RefundedAmount = canceledOrders.Sum(o => o.TotalAmount),
            TopSellingItems = topSelling,
            CategoryBreakdowns = groupedCats.ToList(),
            RecentCanceledOrders = canceledOrders.Take(10).Select(o => new CanceledOrderSummaryRow
            {
                OrderId = o.Id,
                DailyOrderNumber = o.DailyOrderNumber > 0 ? o.DailyOrderNumber : o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                PaymentMethod = o.PaymentMethod,
                CancelNote = o.CancelNote ?? "-"
            }).ToList()
        };

        return View(viewModel);
    }
}
