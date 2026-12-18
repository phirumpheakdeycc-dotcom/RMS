using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.Models.ViewModels;

namespace RestaurantManagement.Controllers;

[RestaurantManagement.Services.PermissionAuthorize("Inventory")]
public class InventoryController : Controller
{
    private readonly ApplicationDbContext _context;
    private static readonly string[] DefaultUnits = { "pcs", "kg", "g", "liters", "ml", "slices", "cans", "packs", "bottles" };

    public InventoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, string? category, string? stockStatus)
    {
        var allItems = await _context.InventoryItems
            .OrderBy(i => i.Category)
            .ThenBy(i => i.Name)
            .ToListAsync();

        var ingredientCategories = await _context.IngredientCategories
            .OrderBy(c => c.Name)
            .ToListAsync();

        var ingredientUnits = await _context.IngredientUnits
            .OrderBy(u => u.Name)
            .ToListAsync();

        var categories = ingredientCategories.Select(c => c.Name)
            .Union(allItems.Select(i => i.Category))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        var units = ingredientUnits.Select(u => u.Name)
            .Union(allItems.Select(i => i.Unit))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(u => u)
            .ToList();

        var outCount = allItems.Count(i => i.CurrentStock <= 0);
        var lowCount = allItems.Count(i => i.CurrentStock > 0 && i.CurrentStock <= i.ParLevel);
        var inCount = allItems.Count(i => i.CurrentStock > i.ParLevel);

        IEnumerable<InventoryItem> query = allItems;

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(i => i.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                     i.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(i => i.Category == category);
        }

        if (stockStatus == "out")
        {
            query = query.Where(i => i.CurrentStock <= 0);
        }
        else if (stockStatus == "low")
        {
            query = query.Where(i => i.CurrentStock > 0 && i.CurrentStock <= i.ParLevel);
        }
        else if (stockStatus == "in")
        {
            query = query.Where(i => i.CurrentStock > i.ParLevel);
        }

        var viewModel = new InventoryIndexViewModel
        {
            Items = query.ToList(),
            Categories = categories,
            IngredientCategories = ingredientCategories,
            IngredientUnits = ingredientUnits,
            Units = units,
            SearchTerm = searchTerm,
            Category = category,
            StockStatus = stockStatus,
            TotalCount = allItems.Count,
            InStockCount = inCount,
            LowStockCount = lowCount,
            OutOfStockCount = outCount
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Transactions(string? searchTerm, string? transactionType, string? category, DateTime? startDate, DateTime? endDate, string sort = "newest", int page = 1)
    {
        const int pageSize = 12;
        if (page < 1) page = 1;

        var allTypes = await _context.StockTransactions
            .Select(st => st.TransactionType)
            .ToListAsync();

        var knownTypes = new[] { "SaleDeduction", "Restock", "Waste", "Adjustment" };
        var typeCounts = knownTypes.ToDictionary(t => t, t => allTypes.Count(x => x == t));

        var query = _context.StockTransactions
            .Include(st => st.InventoryItem)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(transactionType))
        {
            query = query.Where(st => st.TransactionType == transactionType);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(st => st.InventoryItem != null && st.InventoryItem.Category == category);
        }

        if (startDate.HasValue)
        {
            var from = startDate.Value.Date;
            query = query.Where(st => st.CreatedAt >= from);
        }

        if (endDate.HasValue)
        {
            var toExclusive = endDate.Value.Date.AddDays(1);
            query = query.Where(st => st.CreatedAt < toExclusive);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(st =>
                (st.InventoryItem != null && st.InventoryItem.Name.Contains(term)) ||
                (st.Notes != null && st.Notes.Contains(term)));
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        if (page > totalPages) page = totalPages;

        IOrderedQueryable<StockTransaction> orderedQuery = sort switch
        {
            "oldest" => query.OrderBy(st => st.CreatedAt).ThenBy(st => st.Id),
            "qty_desc" => query.OrderByDescending(st => Math.Abs(st.QuantityChanged)).ThenByDescending(st => st.CreatedAt),
            "qty_asc" => query.OrderBy(st => Math.Abs(st.QuantityChanged)).ThenByDescending(st => st.CreatedAt),
            "name_asc" => query.OrderBy(st => st.InventoryItem!.Name).ThenByDescending(st => st.CreatedAt),
            _ => query.OrderByDescending(st => st.CreatedAt).ThenByDescending(st => st.Id)
        };

        var transactions = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var categories = await _context.InventoryItems
            .Select(i => i.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        var viewModel = new StockTransactionsViewModel
        {
            Transactions = transactions,
            Categories = categories,
            SearchTerm = searchTerm,
            TransactionType = transactionType,
            Category = category,
            StartDate = startDate,
            EndDate = endDate,
            Sort = sort,
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalAllCount = allTypes.Count,
            TypeCounts = typeCounts
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustStock(int inventoryItemId, string transactionType, decimal quantity, string? notes)
    {
        if (quantity <= 0)
        {
            TempData["Error"] = "Quantity must be greater than 0.";
            return RedirectToAction(nameof(Index));
        }

        var item = await _context.InventoryItems.FindAsync(inventoryItemId);
        if (item == null) return NotFound();

        var isDeduction = string.Equals(transactionType, "Waste", StringComparison.OrdinalIgnoreCase);
        var normalizedType = isDeduction ? "Waste" :
            string.Equals(transactionType, "Adjustment", StringComparison.OrdinalIgnoreCase) ? "Adjustment" : "Restock";

        decimal delta = isDeduction ? -quantity : quantity;
        if (isDeduction && quantity > item.CurrentStock)
        {
            delta = -item.CurrentStock;
        }

        item.CurrentStock = Math.Max(0m, item.CurrentStock + delta);
        item.LastUpdated = DateTime.Now;

        _context.StockTransactions.Add(new StockTransaction
        {
            InventoryItemId = item.Id,
            TransactionType = normalizedType,
            QuantityChanged = delta,
            CreatedAt = DateTime.Now,
            Notes = string.IsNullOrWhiteSpace(notes) ? $"{normalizedType} recorded" : notes.Trim()
        });

        await _context.SaveChangesAsync();
        TempData["Success"] = $"{item.Name}: {normalizedType} ({(delta >= 0 ? "+" : "")}{delta:0.###} {item.Unit}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InventoryItem model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please provide valid ingredient details.";
            return RedirectToAction(nameof(Index));
        }

        model.LastUpdated = DateTime.Now;
        _context.InventoryItems.Add(model);
        await _context.SaveChangesAsync();

        if (model.CurrentStock > 0)
        {
            _context.StockTransactions.Add(new StockTransaction
            {
                InventoryItemId = model.Id,
                TransactionType = "Restock",
                QuantityChanged = model.CurrentStock,
                CreatedAt = DateTime.Now,
                Notes = "Initial stock added"
            });
            await _context.SaveChangesAsync();
        }

        TempData["Success"] = $"Ingredient \"{model.Name}\" added to inventory.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            TempData["Error"] = "Category name is required.";
            return RedirectToAction(nameof(Index));
        }

        var exists = await _context.IngredientCategories.AnyAsync(c => c.Name.ToLower() == trimmed.ToLower());
        if (exists)
        {
            TempData["Error"] = $"Ingredient category \"{trimmed}\" already exists.";
            return RedirectToAction(nameof(Index));
        }

        _context.IngredientCategories.Add(new IngredientCategory { Name = trimmed });
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Ingredient category \"{trimmed}\" added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(int id, string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            TempData["Error"] = "Category name is required.";
            return RedirectToAction(nameof(Index));
        }

        var cat = await _context.IngredientCategories.FindAsync(id);
        if (cat == null) return NotFound();

        var oldName = cat.Name;
        cat.Name = trimmed;

        var itemsToUpdate = await _context.InventoryItems
            .Where(i => i.Category == oldName)
            .ToListAsync();

        foreach (var item in itemsToUpdate)
        {
            item.Category = trimmed;
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Category \"{oldName}\" renamed to \"{trimmed}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var cat = await _context.IngredientCategories.FindAsync(id);
        if (cat == null) return NotFound();

        var inUse = await _context.InventoryItems.AnyAsync(i => i.Category == cat.Name);
        if (inUse)
        {
            TempData["Error"] = $"Cannot delete \"{cat.Name}\" because ingredients are assigned to it.";
            return RedirectToAction(nameof(Index));
        }

        _context.IngredientCategories.Remove(cat);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Ingredient category \"{cat.Name}\" deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUnit(string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            TempData["Error"] = "Unit name is required.";
            return RedirectToAction(nameof(Index));
        }

        var exists = await _context.IngredientUnits.AnyAsync(u => u.Name.ToLower() == trimmed.ToLower());
        if (exists)
        {
            TempData["Error"] = $"Unit \"{trimmed}\" already exists.";
            return RedirectToAction(nameof(Index));
        }

        _context.IngredientUnits.Add(new IngredientUnit { Name = trimmed });
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Unit \"{trimmed}\" added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditUnit(int id, string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            TempData["Error"] = "Unit name is required.";
            return RedirectToAction(nameof(Index));
        }

        var unit = await _context.IngredientUnits.FindAsync(id);
        if (unit == null) return NotFound();

        var oldName = unit.Name;
        unit.Name = trimmed;

        var itemsToUpdate = await _context.InventoryItems
            .Where(i => i.Unit == oldName)
            .ToListAsync();

        foreach (var item in itemsToUpdate)
        {
            item.Unit = trimmed;
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Unit \"{oldName}\" renamed to \"{trimmed}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUnit(int id)
    {
        var unit = await _context.IngredientUnits.FindAsync(id);
        if (unit == null) return NotFound();

        var inUse = await _context.InventoryItems.AnyAsync(i => i.Unit == unit.Name);
        if (inUse)
        {
            TempData["Error"] = $"Cannot delete unit \"{unit.Name}\" because ingredients are using it.";
            return RedirectToAction(nameof(Index));
        }

        _context.IngredientUnits.Remove(unit);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Unit \"{unit.Name}\" deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditIngredient(int id, string name, string category, string unit, decimal parLevel, decimal unitCost)
    {
        var trimmedName = (name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmedName) || string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(unit))
        {
            TempData["Error"] = "Name, category, and unit are required.";
            return RedirectToAction(nameof(Index));
        }

        var item = await _context.InventoryItems.FindAsync(id);
        if (item == null) return NotFound();

        item.Name = trimmedName;
        item.Category = category;
        item.Unit = unit;
        item.ParLevel = Math.Max(0m, parLevel);
        item.UnitCost = Math.Max(0m, unitCost);
        item.LastUpdated = DateTime.Now;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Ingredient \"{item.Name}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteIngredient(int id)
    {
        var item = await _context.InventoryItems
            .Include(i => i.MenuItemIngredients)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (item == null) return NotFound();

        if (item.MenuItemIngredients.Any())
        {
            _context.MenuItemIngredients.RemoveRange(item.MenuItemIngredients);
        }

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Ingredient \"{item.Name}\" deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTransaction(int id, string transactionType, decimal quantity, string? notes)
    {
        if (quantity <= 0)
        {
            TempData["Error"] = "Quantity must be greater than 0.";
            return RedirectToAction(nameof(Transactions));
        }

        var tx = await _context.StockTransactions
            .Include(t => t.InventoryItem)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (tx == null) return NotFound();

        var isDeduction = string.Equals(transactionType, "Waste", StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(transactionType, "SaleDeduction", StringComparison.OrdinalIgnoreCase);

        var normalizedType = transactionType switch
        {
            "SaleDeduction" => "SaleDeduction",
            "Waste" => "Waste",
            "Adjustment" => "Adjustment",
            _ => "Restock"
        };

        var newDelta = isDeduction ? -quantity : quantity;
        var diff = newDelta - tx.QuantityChanged;

        if (tx.InventoryItem != null)
        {
            tx.InventoryItem.CurrentStock = Math.Max(0m, tx.InventoryItem.CurrentStock + diff);
            tx.InventoryItem.LastUpdated = DateTime.Now;
        }

        tx.TransactionType = normalizedType;
        tx.QuantityChanged = newDelta;
        tx.Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Stock transaction #{tx.Id} updated.";
        return RedirectToAction(nameof(Transactions));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        var tx = await _context.StockTransactions
            .Include(t => t.InventoryItem)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (tx == null) return NotFound();

        if (tx.InventoryItem != null)
        {
            tx.InventoryItem.CurrentStock = Math.Max(0m, tx.InventoryItem.CurrentStock - tx.QuantityChanged);
            tx.InventoryItem.LastUpdated = DateTime.Now;
        }

        _context.StockTransactions.Remove(tx);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Stock transaction #{id} deleted.";
        return RedirectToAction(nameof(Transactions));
    }
}
