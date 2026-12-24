using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.Models.ViewModels;

namespace RestaurantManagement.Controllers;

public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int PageSize = 10;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [RestaurantManagement.Services.PermissionAuthorize("Orders")]
    public async Task<IActionResult> Index(
        OrderStatus? status,
        string? searchTerm,
        OrderType? orderType,
        string? paymentMethod,
        string sortBy = "newest",
        int page = 1)
    {
        if (page < 1) page = 1;

        var allStatuses = await _context.Orders.Select(o => o.Status).ToListAsync();
        var statusCounts = Enum.GetValues<OrderStatus>()
            .ToDictionary(s => s, s => allStatuses.Count(os => os == s));

        var query = _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        if (orderType.HasValue)
        {
            query = query.Where(o => o.OrderType == orderType.Value);
        }

        if (!string.IsNullOrWhiteSpace(paymentMethod))
        {
            query = query.Where(o => o.PaymentMethod == paymentMethod);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            var hasId = int.TryParse(term.TrimStart('#'), out var orderId);
            query = query.Where(o =>
                o.CustomerName.Contains(term) ||
                (o.CustomerEmail != null && o.CustomerEmail.Contains(term)) ||
                o.TableOrRider.Contains(term) ||
                (hasId && o.Id == orderId));
        }

        query = sortBy switch
        {
            "oldest" => query.OrderBy(o => o.OrderDate),
            "total_desc" => query.OrderByDescending(o => o.TotalAmount).ThenByDescending(o => o.OrderDate),
            "total_asc" => query.OrderBy(o => o.TotalAmount).ThenByDescending(o => o.OrderDate),
            "number" => query.OrderByDescending(o => o.DailyOrderNumber).ThenByDescending(o => o.Id),
            _ => query.OrderByDescending(o => o.OrderDate)
        };

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages) page = totalPages;

        var orders = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new OrderListViewModel
        {
            Orders = orders,
            StatusFilter = status,
            OrderTypeFilter = orderType,
            PaymentMethodFilter = paymentMethod,
            SortBy = sortBy,
            SearchTerm = searchTerm,
            ViewMode = "table",
            CurrentPage = page,
            PageSize = PageSize,
            TotalCount = totalCount,
            TotalAllCount = allStatuses.Count,
            StatusCounts = statusCounts
        };

        return View(viewModel);
    }

    [RestaurantManagement.Services.PermissionAuthorize("Kitchen")]
    public async Task<IActionResult> Kitchen(string station = "food")
    {
        station = string.Equals(station, "drink", StringComparison.OrdinalIgnoreCase) ? "drink" : "food";

        var activeOrders = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .ThenInclude(m => m!.Category)
            .Where(o => o.Status == OrderStatus.Pending ||
                        o.Status == OrderStatus.Preparing ||
                        o.Status == OrderStatus.Ready)
            .OrderBy(o => o.OrderDate)
            .ToListAsync();

        ViewBag.Station = station;
        return View(activeOrders);
    }

    [HttpGet]
    [RestaurantManagement.Services.PermissionAuthorize("Orders")]
    public async Task<IActionResult> OrderModalData(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        var callNum = (order.DailyOrderNumber > 0 ? order.DailyOrderNumber : order.Id).ToString("D2");

        return Json(new
        {
            id = order.Id,
            callNumber = callNum,
            orderDate = order.OrderDate.ToString("MMM dd, yyyy HH:mm"),
            receiptDate = order.OrderDate.ToString("yyyy-MM-dd HH:mm"),
            orderType = order.OrderType.ToString(),
            tableOrRider = order.TableOrRider,
            status = order.Status.ToString(),
            cancelNote = order.CancelNote ?? string.Empty,
            isPaid = order.IsPaid || order.Status == OrderStatus.Paid,
            paymentMethod = order.PaymentMethod,
            cashReceived = order.CashReceived,
            changeAmount = order.ChangeAmount,
            subtotal = order.Subtotal,
            discountPercent = order.DiscountPercent,
            discountAmount = order.DiscountAmount,
            taxAmount = order.TaxAmount,
            totalAmount = order.TotalAmount,
            items = order.OrderItems.Select(oi => new
            {
                name = oi.MenuItem != null ? oi.MenuItem.Name : $"Item #{oi.MenuItemId}",
                quantity = oi.Quantity,
                unitPrice = oi.UnitPrice,
                lineTotal = oi.Quantity * oi.UnitPrice
            })
        });
    }

    [RestaurantManagement.Services.PermissionAuthorize("Orders")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        return View(order);
    }

    [RestaurantManagement.Services.PermissionAuthorize("Orders")]
    public async Task<IActionResult> Receipt(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        return View(order);
    }

    [RestaurantManagement.Services.PermissionAuthorize("POS")]
    public async Task<IActionResult> Create()
    {
        var setting = await GetAppSettingAsync();
        var (dayStart, dayEnd) = GetBusinessDayRange(setting);
        var maxDaily = await _context.Orders
            .Where(o => o.OrderDate >= dayStart && o.OrderDate < dayEnd)
            .Select(o => (int?)o.DailyOrderNumber)
            .MaxAsync() ?? 0;

        ViewBag.NextOrderNumber = maxDaily + 1;

        var viewModel = new OrderFormViewModel
        {
            OrderType = OrderType.DineIn
        };
        await PopulatePosCollectionsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("POS")]
    public async Task<IActionResult> Create(OrderFormViewModel model)
    {
        var validItems = model.Items?
            .Where(i => i.MenuItemId > 0 && i.Quantity >= 1)
            .ToList() ?? new List<OrderItemInputViewModel>();

        if (!validItems.Any())
        {
            ModelState.AddModelError(string.Empty, "Please add at least one menu item to the order.");
        }

        ModelState.Remove(nameof(model.CustomerName));
        ModelState.Remove(nameof(model.TableOrRider));
        ModelState.Remove(nameof(model.DiningTableId));

        if (!ModelState.IsValid)
        {
            await PopulatePosCollectionsAsync(model);
            return View(model);
        }

        var menuItemIds = validItems.Select(i => i.MenuItemId).Distinct().ToList();
        var menuItemsMap = await _context.MenuItems
            .Where(m => menuItemIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id);

        var orderItems = new List<OrderItem>();
        decimal subtotal = 0m;

        foreach (var grouped in validItems.GroupBy(i => i.MenuItemId))
        {
            if (!menuItemsMap.TryGetValue(grouped.Key, out var menuItem))
            {
                ModelState.AddModelError(string.Empty, "One or more selected menu items could not be found.");
                await PopulatePosCollectionsAsync(model);
                return View(model);
            }

            var totalQty = Math.Min(100, grouped.Sum(g => g.Quantity));
            var unitPrice = menuItem.Price;
            subtotal += unitPrice * totalQty;

            orderItems.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                Quantity = totalQty,
                UnitPrice = unitPrice
            });
        }

        var setting = await GetAppSettingAsync();
        var discountPercent = Math.Clamp(model.DiscountPercent, 0m, 100m);
        var (_, discountAmount, taxAndServiceAmount, grandTotal) =
            await CalculateOrderTotalsAsync(orderItems, menuItemsMap, discountPercent, setting);

        await using var tx = await _context.Database.BeginTransactionAsync();

        var (dayStart, dayEnd) = GetBusinessDayRange(setting);
        var maxDaily = await _context.Orders
            .Where(o => o.OrderDate >= dayStart && o.OrderDate < dayEnd)
            .Select(o => (int?)o.DailyOrderNumber)
            .MaxAsync() ?? 0;

        var dailyNumber = maxDaily + 1;
        var label = $"#{dailyNumber:D2}";

        DiningTable? selectedTable = null;
        if (model.OrderType == OrderType.DineIn && model.DiningTableId.HasValue)
        {
            selectedTable = await _context.DiningTables.FindAsync(model.DiningTableId.Value);
        }

        var tableOrRider = selectedTable != null
            ? $"{selectedTable.TableNumber} · {label}"
            : label;

        var paymentMethod = string.IsNullOrWhiteSpace(model.PaymentMethod) ? "Cash" : model.PaymentMethod.Trim();
        var cashReceived = paymentMethod == "Cash"
            ? (model.CashReceived > 0 ? Math.Round(model.CashReceived, 2) : grandTotal)
            : 0m;
        var changeAmount = paymentMethod == "Cash"
            ? Math.Max(0m, cashReceived - grandTotal)
            : 0m;

        var order = new Order
        {
            CustomerName = $"Order {label}",
            CustomerEmail = model.CustomerEmail,
            OrderType = model.OrderType,
            DiningTableId = selectedTable?.Id,
            TableOrRider = tableOrRider,
            Priority = OrderPriority.Medium,
            Status = OrderStatus.Pending,
            OrderDate = DateTime.Now,
            DailyOrderNumber = dailyNumber,
            IsPaid = true,
            PaymentMethod = paymentMethod,
            CashReceived = cashReceived,
            ChangeAmount = changeAmount,
            Subtotal = subtotal,
            DiscountPercent = discountPercent,
            DiscountAmount = discountAmount,
            TaxAmount = taxAndServiceAmount,
            TotalAmount = grandTotal,
            OrderItems = orderItems
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        if (selectedTable != null)
        {
            selectedTable.Status = TableStatus.Occupied;
            selectedTable.ActiveOrderId = order.Id;
        }

        var lowStockNames = await DeductStockForOrderAsync(order);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        await RestaurantManagement.Services.AuditLogger.LogAsync(_context, HttpContext, "POS", "OrderPlaced", $"Placed Order {label} ({order.OrderType}, {order.PaymentMethod}, {order.TotalAmount:C2}).");

        TempData["Success"] = $"Order {label} paid ({order.TotalAmount:C2}) and sent to Kitchen.";
        if (lowStockNames.Any())
        {
            TempData["Error"] = $"Low stock alert: {string.Join(", ", lowStockNames)}.";
        }
        return RedirectToAction(nameof(Receipt), new { id = order.Id });
    }

    [RestaurantManagement.Services.PermissionAuthorize("POS")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        var viewModel = new OrderFormViewModel
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CustomerEmail = order.CustomerEmail,
            OrderType = order.OrderType,
            DiningTableId = order.DiningTableId,
            TableOrRider = order.TableOrRider,
            Priority = order.Priority,
            Status = order.Status,
            DiscountPercent = order.DiscountPercent,
            Items = order.OrderItems.Select(oi => new OrderItemInputViewModel
            {
                MenuItemId = oi.MenuItemId,
                Quantity = oi.Quantity
            }).ToList()
        };

        await PopulatePosCollectionsAsync(viewModel, order.OrderItems.Select(oi => oi.MenuItemId));

        if (!viewModel.Items.Any())
        {
            viewModel.Items.Add(new OrderItemInputViewModel { Quantity = 1 });
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("POS")]
    public async Task<IActionResult> Edit(int id, OrderFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        var validItems = model.Items?
            .Where(i => i.MenuItemId > 0 && i.Quantity >= 1)
            .ToList() ?? new List<OrderItemInputViewModel>();

        if (!validItems.Any())
        {
            ModelState.AddModelError(string.Empty, "An order must contain at least one menu item.");
        }

        ModelState.Remove(nameof(model.CustomerName));
        ModelState.Remove(nameof(model.TableOrRider));
        ModelState.Remove(nameof(model.DiningTableId));

        if (!ModelState.IsValid)
        {
            await PopulatePosCollectionsAsync(model);
            return View(model);
        }

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        // Enforce lock on previously ordered items once order is no longer Pending
        if (order.Status != OrderStatus.Pending)
        {
            var submittedByMenu = validItems
                .GroupBy(i => i.MenuItemId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

            foreach (var existing in order.OrderItems)
            {
                if (!submittedByMenu.TryGetValue(existing.MenuItemId, out var newQty) || newQty < existing.Quantity)
                {
                    ModelState.AddModelError(string.Empty, "Previously ordered items are locked once preparation starts and cannot be removed or reduced.");
                    model.Status = order.Status;
                    model.Items = order.OrderItems.Select(oi => new OrderItemInputViewModel
                    {
                        MenuItemId = oi.MenuItemId,
                        Quantity = oi.Quantity
                    }).ToList();
                    await PopulatePosCollectionsAsync(model, order.OrderItems.Select(oi => oi.MenuItemId));
                    return View(model);
                }
            }
        }

        var menuItemIds = validItems.Select(i => i.MenuItemId).Distinct().ToList();
        var menuItemsMap = await _context.MenuItems
            .Where(m => menuItemIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id);

        _context.OrderItems.RemoveRange(order.OrderItems);

        var newOrderItems = new List<OrderItem>();
        decimal subtotal = 0m;

        foreach (var grouped in validItems.GroupBy(i => i.MenuItemId))
        {
            if (!menuItemsMap.TryGetValue(grouped.Key, out var menuItem))
            {
                ModelState.AddModelError(string.Empty, "One or more selected menu items could not be found.");
                await PopulatePosCollectionsAsync(model);
                return View(model);
            }

            var totalQty = Math.Min(100, grouped.Sum(g => g.Quantity));
            var unitPrice = menuItem.Price;
            subtotal += unitPrice * totalQty;

            newOrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                MenuItemId = menuItem.Id,
                Quantity = totalQty,
                UnitPrice = unitPrice
            });
        }

        var setting = await GetAppSettingAsync();
        var discountPercent = Math.Clamp(model.DiscountPercent, 0m, 100m);
        var (_, discountAmount, taxAndServiceAmount, grandTotal) =
            await CalculateOrderTotalsAsync(newOrderItems, menuItemsMap, discountPercent, setting);

        var label = $"#{(order.DailyOrderNumber > 0 ? order.DailyOrderNumber : order.Id):D2}";
        var oldTableId = order.DiningTableId;

        DiningTable? selectedTable = null;
        if (model.OrderType == OrderType.DineIn && model.DiningTableId.HasValue)
        {
            selectedTable = await _context.DiningTables.FindAsync(model.DiningTableId.Value);
        }

        order.OrderType = model.OrderType;
        order.DiningTableId = selectedTable?.Id;
        order.TableOrRider = selectedTable != null
            ? $"{selectedTable.TableNumber} · {label}"
            : label;

        if (oldTableId.HasValue && oldTableId != order.DiningTableId)
        {
            await ReleaseTableForOrderAsync(order.Id);
        }
        if (selectedTable != null)
        {
            selectedTable.Status = TableStatus.Occupied;
            selectedTable.ActiveOrderId = order.Id;
        }
        order.Subtotal = subtotal;
        order.DiscountPercent = discountPercent;
        order.DiscountAmount = discountAmount;
        order.TaxAmount = taxAndServiceAmount;
        order.TotalAmount = grandTotal;
        order.OrderItems = newOrderItems;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Order #{order.Id} updated successfully.";
        return RedirectToAction(nameof(Index), new { openDetail = order.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("Orders")]
    public async Task<IActionResult> Pay(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        if (order.IsPaid || order.Status == OrderStatus.Paid)
        {
            TempData["Error"] = $"Order #{order.Id} has already been paid.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (order.Status == OrderStatus.Canceled)
        {
            TempData["Error"] = $"Order #{order.Id} is canceled and cannot be paid.";
            return RedirectToAction(nameof(Details), new { id });
        }

        await using var tx = await _context.Database.BeginTransactionAsync();
        order.IsPaid = true;
        if (order.Status == OrderStatus.Paid)
        {
            order.Status = OrderStatus.Pending;
        }
        var lowStockNames = await DeductStockForOrderAsync(order);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        await RestaurantManagement.Services.AuditLogger.LogAsync(_context, HttpContext, "Orders", "OrderPaid", $"Paid Order #{order.Id} ({order.TotalAmount:C2}).");

        TempData["Success"] = $"Order #{order.Id} paid ({order.TotalAmount:C2}).";
        if (lowStockNames.Any())
        {
            TempData["Error"] = $"Low stock alert: {string.Join(", ", lowStockNames)}.";
        }
        return RedirectToAction(nameof(Index), new { openDetail = order.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("Orders")]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus, string? returnTo, OrderStatus? status, string? searchTerm, string viewMode = "table", int page = 1)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        await using var tx = await _context.Database.BeginTransactionAsync();
        order.Status = newStatus;

        if (newStatus == OrderStatus.Canceled)
        {
            await ReleaseTableForOrderAsync(order.Id);
        }

        if (newStatus == OrderStatus.Paid || newStatus == OrderStatus.Served)
        {
            await DeductStockForOrderAsync(order);
        }

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        TempData["Success"] = $"Order #{order.Id} marked as {newStatus}.";

        if (string.Equals(returnTo, "kitchen", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction(nameof(Kitchen));
        }

        return RedirectToAction(nameof(Index), new { status, searchTerm, viewMode, page });
    }

    private static bool IsDrinkItem(OrderItem item)
    {
        var catName = item.MenuItem?.Category?.Name ?? string.Empty;
        return catName.Contains("Drink", StringComparison.OrdinalIgnoreCase) ||
               catName.Contains("Beverage", StringComparison.OrdinalIgnoreCase);
    }

    private static bool MatchesStation(OrderItem item, string station)
    {
        var isDrink = IsDrinkItem(item);
        return string.Equals(station, "drink", StringComparison.OrdinalIgnoreCase) ? isDrink : !isDrink;
    }

    private static void SyncOrderStatusFromItems(Order order)
    {
        if (!order.OrderItems.Any()) return;

        if (order.OrderItems.All(i => i.ItemStatus == OrderItemStatus.Served))
        {
            order.Status = OrderStatus.Served;
        }
        else if (order.OrderItems.All(i => i.ItemStatus == OrderItemStatus.Ready || i.ItemStatus == OrderItemStatus.Served))
        {
            order.Status = OrderStatus.Ready;
        }
        else if (order.OrderItems.Any(i => i.ItemStatus == OrderItemStatus.Preparing || i.ItemStatus == OrderItemStatus.Ready || i.ItemStatus == OrderItemStatus.Served))
        {
            order.Status = OrderStatus.Preparing;
        }
        else
        {
            order.Status = OrderStatus.Pending;
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("Kitchen")]
    public async Task<IActionResult> StartStationPrep(int id, string station = "food")
    {
        station = string.Equals(station, "drink", StringComparison.OrdinalIgnoreCase) ? "drink" : "food";
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .ThenInclude(m => m!.Category)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        foreach (var item in order.OrderItems.Where(i => MatchesStation(i, station) && i.ItemStatus == OrderItemStatus.Pending))
        {
            item.ItemStatus = OrderItemStatus.Preparing;
        }

        SyncOrderStatusFromItems(order);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Kitchen), new { station });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("Kitchen")]
    public async Task<IActionResult> BackToStationPending(int id, string station = "food")
    {
        station = string.Equals(station, "drink", StringComparison.OrdinalIgnoreCase) ? "drink" : "food";
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .ThenInclude(m => m!.Category)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        foreach (var item in order.OrderItems.Where(i => MatchesStation(i, station) && i.ItemStatus == OrderItemStatus.Preparing))
        {
            item.ItemStatus = OrderItemStatus.Pending;
        }

        SyncOrderStatusFromItems(order);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Kitchen), new { station });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("Kitchen")]
    public async Task<IActionResult> MarkItemsReady(int id, int[]? selectedItemIds, string station = "food")
    {
        station = string.Equals(station, "drink", StringComparison.OrdinalIgnoreCase) ? "drink" : "food";
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .ThenInclude(m => m!.Category)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        var prepItems = order.OrderItems
            .Where(i => MatchesStation(i, station) && i.ItemStatus == OrderItemStatus.Preparing)
            .ToList();

        if (selectedItemIds == null || selectedItemIds.Length == 0)
        {
            foreach (var item in prepItems)
            {
                item.ItemStatus = OrderItemStatus.Ready;
            }
        }
        else
        {
            var selectedSet = selectedItemIds.ToHashSet();
            foreach (var item in prepItems.Where(i => selectedSet.Contains(i.Id)))
            {
                item.ItemStatus = OrderItemStatus.Ready;
            }
        }

        SyncOrderStatusFromItems(order);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Kitchen), new { station });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("Kitchen")]
    public async Task<IActionResult> CompleteReadyItems(int id, string station = "food")
    {
        station = string.Equals(station, "drink", StringComparison.OrdinalIgnoreCase) ? "drink" : "food";
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .ThenInclude(m => m!.Category)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        foreach (var item in order.OrderItems.Where(i => MatchesStation(i, station) && i.ItemStatus == OrderItemStatus.Ready))
        {
            item.ItemStatus = OrderItemStatus.Served;
        }

        SyncOrderStatusFromItems(order);

        if (order.Status == OrderStatus.Served)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();
            await DeductStockForOrderAsync(order);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            TempData["Success"] = $"Order #{order.Id} completed and served.";
        }
        else
        {
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Ready items for Order #{order.Id} served.";
        }

        return RedirectToAction(nameof(Kitchen), new { station });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("Kitchen")]
    public async Task<IActionResult> BackFromReady(int id, string station = "food")
    {
        station = string.Equals(station, "drink", StringComparison.OrdinalIgnoreCase) ? "drink" : "food";
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .ThenInclude(m => m!.Category)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        foreach (var item in order.OrderItems.Where(i => MatchesStation(i, station) && i.ItemStatus == OrderItemStatus.Ready))
        {
            item.ItemStatus = OrderItemStatus.Preparing;
        }

        SyncOrderStatusFromItems(order);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Kitchen), new { station });
    }

    [RestaurantManagement.Services.PermissionAuthorize("OrderCancel")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        return View(order);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [RestaurantManagement.Services.PermissionAuthorize("OrderCancel")]
    public async Task<IActionResult> DeleteConfirmed(int id, string? cancelNote)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        if (string.IsNullOrWhiteSpace(cancelNote))
        {
            TempData["Error"] = "Please enter a note before canceling and refunding an order.";
            return RedirectToAction(nameof(Index), new { openDetail = id });
        }

        await using var tx = await _context.Database.BeginTransactionAsync();

        await ReleaseTableForOrderAsync(order.Id);

        var wasPaid = order.IsPaid || order.Status == OrderStatus.Paid;
        order.Status = OrderStatus.Canceled;
        order.IsPaid = false;
        order.CancelNote = cancelNote.Trim();

        // Restore deducted stock if not already restored
        var alreadyRestored = await _context.StockTransactions
            .AnyAsync(st => st.OrderId == order.Id && st.TransactionType == "Adjustment");
        if (!alreadyRestored)
        {
            var deductions = await _context.StockTransactions
                .Include(st => st.InventoryItem)
                .Where(st => st.OrderId == order.Id && st.TransactionType == "SaleDeduction")
                .ToListAsync();

            var now = DateTime.Now;
            foreach (var ded in deductions)
            {
                if (ded.InventoryItem == null) continue;
                var restoreQty = Math.Abs(ded.QuantityChanged);
                ded.InventoryItem.CurrentStock += restoreQty;
                ded.InventoryItem.LastUpdated = now;

                _context.StockTransactions.Add(new StockTransaction
                {
                    InventoryItemId = ded.InventoryItemId,
                    OrderId = order.Id,
                    TransactionType = "Adjustment",
                    QuantityChanged = restoreQty,
                    CreatedAt = now,
                    Notes = $"Order #{order.Id} canceled & refunded: {order.CancelNote}"
                });
            }
        }

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        var callNum = (order.DailyOrderNumber > 0 ? order.DailyOrderNumber : order.Id).ToString("D2");
        await RestaurantManagement.Services.AuditLogger.LogAsync(_context, HttpContext, "Orders", "OrderCanceled", $"Canceled Order #{callNum} (Refunded: {wasPaid}, Note: {order.CancelNote}).");
        TempData["Success"] = wasPaid
            ? $"Order #{callNum} canceled and refunded ({order.TotalAmount:C2})."
            : $"Order #{callNum} canceled.";
        return RedirectToAction(nameof(Index), new { status = OrderStatus.Canceled });
    }

    private async Task<List<string>> DeductStockForOrderAsync(Order order)
    {
        var lowStockAlerts = new List<string>();

        var alreadyDeducted = await _context.StockTransactions
            .AnyAsync(st => st.OrderId == order.Id && st.TransactionType == "SaleDeduction");
        if (alreadyDeducted)
        {
            return lowStockAlerts;
        }

        var menuIds = order.OrderItems.Select(oi => oi.MenuItemId).Distinct().ToList();
        if (!menuIds.Any())
        {
            return lowStockAlerts;
        }

        var recipes = await _context.MenuItemIngredients
            .Include(mi => mi.InventoryItem)
            .Where(mi => menuIds.Contains(mi.MenuItemId))
            .ToListAsync();

        var deductionsByInv = new Dictionary<int, (InventoryItem Item, decimal Qty)>();
        foreach (var orderItem in order.OrderItems)
        {
            foreach (var recipe in recipes.Where(r => r.MenuItemId == orderItem.MenuItemId))
            {
                if (recipe.InventoryItem == null) continue;
                var amount = orderItem.Quantity * recipe.QuantityRequired;
                if (deductionsByInv.TryGetValue(recipe.InventoryItemId, out var existing))
                {
                    deductionsByInv[recipe.InventoryItemId] = (existing.Item, existing.Qty + amount);
                }
                else
                {
                    deductionsByInv[recipe.InventoryItemId] = (recipe.InventoryItem, amount);
                }
            }
        }

        var now = DateTime.Now;
        foreach (var (_, (invItem, totalDeducted)) in deductionsByInv)
        {
            if (totalDeducted <= 0) continue;

            invItem.CurrentStock = Math.Max(0m, invItem.CurrentStock - totalDeducted);
            invItem.LastUpdated = now;

            _context.StockTransactions.Add(new StockTransaction
            {
                InventoryItemId = invItem.Id,
                OrderId = order.Id,
                TransactionType = "SaleDeduction",
                QuantityChanged = -totalDeducted,
                CreatedAt = now,
                Notes = $"Order #{order.Id} sale deduction"
            });

            if (invItem.CurrentStock <= invItem.ParLevel)
            {
                lowStockAlerts.Add($"{invItem.Name} ({invItem.CurrentStock:0.###} {invItem.Unit})");
            }
        }

        return lowStockAlerts;
    }

    private async Task ReleaseTableForOrderAsync(int orderId)
    {
        var tables = await _context.DiningTables
            .Where(t => t.ActiveOrderId == orderId)
            .ToListAsync();

        foreach (var table in tables)
        {
            var otherActive = await _context.Orders
                .Where(o => o.Id != orderId &&
                            o.DiningTableId == table.Id &&
                            (o.Status == OrderStatus.Pending || o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Ready))
                .OrderByDescending(o => o.OrderDate)
                .FirstOrDefaultAsync();

            if (otherActive != null)
            {
                table.Status = TableStatus.Occupied;
                table.ActiveOrderId = otherActive.Id;
            }
            else
            {
                table.Status = TableStatus.Available;
                table.ActiveOrderId = null;
            }
        }
    }

    private async Task PopulatePosCollectionsAsync(OrderFormViewModel model, IEnumerable<int>? includeExistingIds = null)
    {
        model.AvailableMenuItems = await GetAvailableMenuItemsAsync(includeExistingIds);
        model.Categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync();
        model.AvailableTables = await _context.DiningTables
            .Where(t => t.Status == TableStatus.Available || t.Status == TableStatus.Occupied || (model.DiningTableId.HasValue && t.Id == model.DiningTableId.Value))
            .OrderBy(t => t.TableNumber)
            .ToListAsync();

        ViewBag.AppSetting = await GetAppSettingAsync();
        ViewBag.ActivePromotions = await _context.PromotionRules
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync();
    }

    private async Task<AppSetting> GetAppSettingAsync()
    {
        return await _context.AppSettings.AsNoTracking().FirstOrDefaultAsync() ?? new AppSetting();
    }

    private static (DateTime Start, DateTime End) GetBusinessDayRange(AppSetting setting)
    {
        if (!TimeSpan.TryParse(setting.OrderNumberResetTime, out var resetSpan))
        {
            resetSpan = TimeSpan.Zero;
        }
        var now = DateTime.Now;
        var todayReset = now.Date.Add(resetSpan);
        var start = now >= todayReset ? todayReset : todayReset.AddDays(-1);
        var end = start.AddDays(1);
        if (setting.OrderNumberResetAt.HasValue && setting.OrderNumberResetAt.Value > start)
        {
            start = setting.OrderNumberResetAt.Value;
        }
        return (start, end);
    }

    private async Task<(decimal Subtotal, decimal DiscountAmount, decimal TaxAndServiceAmount, decimal GrandTotal)>
        CalculateOrderTotalsAsync(
            List<OrderItem> orderItems,
            Dictionary<int, MenuItem> menuItemsMap,
            decimal manualDiscountPercent,
            AppSetting setting)
    {
        var subtotal = orderItems.Sum(oi => oi.UnitPrice * oi.Quantity);
        var activePromos = await _context.PromotionRules
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync();

        decimal promoDiscount = 0m;
        foreach (var promo in activePromos)
        {
            var catIds = promo.ParsedCategoryIds;
            var itemIds = promo.ParsedMenuItemIds;

            // Multi-item MenuItem promotion = Combo: discount applies ONLY when all items in the combo are present
            if (promo.TargetType == "MenuItem" && itemIds.Count > 1)
            {
                var qtyByItem = orderItems
                    .GroupBy(oi => oi.MenuItemId)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

                var comboCount = itemIds.Min(id => qtyByItem.TryGetValue(id, out var q) ? q : 0);
                if (comboCount <= 0) continue;

                var priceByItem = orderItems
                    .GroupBy(oi => oi.MenuItemId)
                    .ToDictionary(g => g.Key, g => g.First().UnitPrice);

                var singleComboPrice = itemIds.Sum(id => priceByItem.TryGetValue(id, out var p) ? p : 0m);
                var comboSub = comboCount * singleComboPrice;

                if (promo.RuleType == "PercentDiscount")
                {
                    promoDiscount += comboSub * (Math.Clamp(promo.DiscountValue, 0m, 100m) / 100m);
                }
                else if (promo.RuleType == "FixedDiscount")
                {
                    promoDiscount += Math.Min(comboSub, comboCount * Math.Max(0m, promo.DiscountValue));
                }
                else if (promo.RuleType == "BuyXGetYFree")
                {
                    var buyQ = Math.Max(1, promo.BuyQuantity);
                    var freeQ = Math.Max(1, promo.FreeQuantity);
                    var freeSets = (comboCount / (buyQ + freeQ)) * freeQ;
                    promoDiscount += freeSets * singleComboPrice;
                }
                continue;
            }

            var matching = orderItems.Where(oi => promo.TargetType switch
            {
                "Category" => catIds.Any() &&
                              menuItemsMap.TryGetValue(oi.MenuItemId, out var m) &&
                              catIds.Contains(m.CategoryId),
                "MenuItem" => itemIds.Any() && itemIds.Contains(oi.MenuItemId),
                _ => true
            }).ToList();

            if (!matching.Any()) continue;

            var targetSub = matching.Sum(oi => oi.UnitPrice * oi.Quantity);
            if (promo.RuleType == "PercentDiscount")
            {
                promoDiscount += targetSub * (Math.Clamp(promo.DiscountValue, 0m, 100m) / 100m);
            }
            else if (promo.RuleType == "FixedDiscount")
            {
                promoDiscount += Math.Min(targetSub, Math.Max(0m, promo.DiscountValue));
            }
            else if (promo.RuleType == "BuyXGetYFree")
            {
                var buyQ = Math.Max(1, promo.BuyQuantity);
                var freeQ = Math.Max(1, promo.FreeQuantity);
                var bundleSize = buyQ + freeQ;
                var totalQty = matching.Sum(oi => oi.Quantity);
                var freeUnitsRemaining = (totalQty / bundleSize) * freeQ;

                foreach (var oi in matching.OrderBy(x => x.UnitPrice))
                {
                    if (freeUnitsRemaining <= 0) break;
                    var take = Math.Min(oi.Quantity, freeUnitsRemaining);
                    promoDiscount += take * oi.UnitPrice;
                    freeUnitsRemaining -= take;
                }
            }
        }

        var manualDiscount = Math.Round(subtotal * (Math.Clamp(manualDiscountPercent, 0m, 100m) / 100m), 2);
        var totalDiscount = Math.Min(subtotal, Math.Round(promoDiscount, 2) + manualDiscount);
        var discountedSubtotal = Math.Max(0m, subtotal - totalDiscount);

        var taxAmount = Math.Round(discountedSubtotal * (Math.Clamp(setting.TaxRatePercent, 0m, 100m) / 100m), 2);
        var serviceCharge = Math.Round(discountedSubtotal * (Math.Clamp(setting.ServiceChargePercent, 0m, 100m) / 100m), 2);
        var taxAndService = taxAmount + serviceCharge;
        var rawTotal = discountedSubtotal + taxAndService;

        var grandTotal = setting.RoundingMode switch
        {
            "nearest_005" => Math.Round(rawTotal * 20m, MidpointRounding.AwayFromZero) / 20m,
            "nearest_1" => Math.Round(rawTotal, 0, MidpointRounding.AwayFromZero),
            _ => Math.Round(rawTotal, 2)
        };

        return (subtotal, totalDiscount, taxAndService, grandTotal);
    }

    private async Task<List<MenuItem>> GetAvailableMenuItemsAsync(IEnumerable<int>? includeExistingIds = null)
    {
        var existingSet = includeExistingIds?.ToHashSet() ?? new HashSet<int>();
        return await _context.MenuItems
            .Include(m => m.Category)
            .Where(m => m.IsAvailable || existingSet.Contains(m.Id))
            .OrderBy(m => m.DisplayOrder)
            .ThenBy(m => m.Name)
            .ToListAsync();
    }
}
