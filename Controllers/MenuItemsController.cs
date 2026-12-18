using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.Models.ViewModels;

namespace RestaurantManagement.Controllers;

[RestaurantManagement.Services.PermissionAuthorize("Menu")]
public class MenuItemsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private const int PageSize = 15;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

    public MenuItemsController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? searchTerm, int? categoryId, string sort = "order", int page = 1)
    {
        if (page < 1) page = 1;

        if (await _context.MenuItems.AnyAsync(m => m.DisplayOrder == 0))
        {
            var allOrdered = await _context.MenuItems
                .OrderBy(m => m.Category!.DisplayOrder)
                .ThenBy(m => m.Name)
                .ToListAsync();
            for (var i = 0; i < allOrdered.Count; i++)
            {
                allOrdered[i].DisplayOrder = i + 1;
            }
            await _context.SaveChangesAsync();
        }

        var query = _context.MenuItems
            .Include(m => m.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(m => m.Name.Contains(term) || (m.Description != null && m.Description.Contains(term)));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(m => m.CategoryId == categoryId.Value);
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages) page = totalPages;

        IOrderedQueryable<MenuItem> orderedQuery = sort switch
        {
            "category" => query.OrderBy(m => m.Category!.DisplayOrder).ThenBy(m => m.DisplayOrder).ThenBy(m => m.Name),
            "name_asc" => query.OrderBy(m => m.Name),
            "name_desc" => query.OrderByDescending(m => m.Name),
            "price_asc" => query.OrderBy(m => m.Price).ThenBy(m => m.Name),
            "price_desc" => query.OrderByDescending(m => m.Price).ThenBy(m => m.Name),
            _ => query.OrderBy(m => m.DisplayOrder).ThenBy(m => m.Id)
        };

        var items = await orderedQuery
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new MenuItemListViewModel
        {
            Items = items,
            SearchTerm = searchTerm,
            CategoryId = categoryId,
            Sort = sort,
            Categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync(),
            CurrentPage = page,
            PageSize = PageSize,
            TotalCount = totalCount
        };

        ViewBag.InventoryItems = await _context.InventoryItems.OrderBy(i => i.Name).ToListAsync();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder([FromBody] int[] orderedIds)
    {
        if (orderedIds == null || orderedIds.Length == 0)
            return BadRequest();

        var items = await _context.MenuItems.OrderBy(m => m.DisplayOrder).ThenBy(m => m.Id).ToListAsync();
        var map = items.ToDictionary(m => m.Id);

        // Preserve the existing DisplayOrder slots of the dragged page/subset
        var slots = orderedIds
            .Where(id => map.ContainsKey(id))
            .Select(id => map[id].DisplayOrder)
            .OrderBy(o => o)
            .ToList();

        for (var i = 0; i < orderedIds.Length && i < slots.Count; i++)
        {
            if (map.TryGetValue(orderedIds[i], out var item))
            {
                item.DisplayOrder = slots[i];
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int id, string direction, string? searchTerm, int? categoryId, string sort = "order", int page = 1)
    {
        var query = _context.MenuItems.AsQueryable();
        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(m => m.CategoryId == categoryId.Value);
        }

        var items = await query
            .OrderBy(m => m.DisplayOrder)
            .ThenBy(m => m.Id)
            .ToListAsync();

        var index = items.FindIndex(m => m.Id == id);
        if (index < 0) return NotFound();

        var swapIndex = direction == "up" ? index - 1 : index + 1;
        if (swapIndex >= 0 && swapIndex < items.Count)
        {
            (items[index].DisplayOrder, items[swapIndex].DisplayOrder) = (items[swapIndex].DisplayOrder, items[index].DisplayOrder);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new { searchTerm, categoryId, sort = "order", page });
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new MenuItemFormViewModel
        {
            IsAvailable = true,
            Categories = await GetCategorySelectListAsync()
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuItemFormViewModel model)
    {
        ValidateImageFile(model.ImageFile);

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategorySelectListAsync();
            return View(model);
        }

        string? imageUrl = null;
        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            imageUrl = await SaveImageAsync(model.ImageFile);
        }

        var maxOrder = await _context.MenuItems.Select(m => (int?)m.DisplayOrder).MaxAsync() ?? 0;

        var menuItem = new MenuItem
        {
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            ImageUrl = imageUrl,
            IsAvailable = model.IsAvailable,
            CategoryId = model.CategoryId,
            DisplayOrder = maxOrder + 1
        };

        _context.MenuItems.Add(menuItem);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Menu item \"{menuItem.Name}\" added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var menuItem = await _context.MenuItems.FindAsync(id);
        if (menuItem == null) return NotFound();

        var viewModel = new MenuItemFormViewModel
        {
            Id = menuItem.Id,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            ImageUrl = menuItem.ImageUrl,
            IsAvailable = menuItem.IsAvailable,
            CategoryId = menuItem.CategoryId,
            Categories = await GetCategorySelectListAsync()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MenuItemFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        ValidateImageFile(model.ImageFile);

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategorySelectListAsync();
            return View(model);
        }

        var menuItem = await _context.MenuItems.FindAsync(id);
        if (menuItem == null) return NotFound();

        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            DeleteImageFileIfExists(menuItem.ImageUrl);
            menuItem.ImageUrl = await SaveImageAsync(model.ImageFile);
        }

        menuItem.Name = model.Name;
        menuItem.Description = model.Description;
        menuItem.Price = model.Price;
        menuItem.IsAvailable = model.IsAvailable;
        menuItem.CategoryId = model.CategoryId;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Menu item \"{menuItem.Name}\" updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var menuItem = await _context.MenuItems
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null) return NotFound();

        return View(menuItem);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var menuItem = await _context.MenuItems
            .Include(m => m.OrderItems)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null) return NotFound();

        if (menuItem.OrderItems.Any())
        {
            _context.OrderItems.RemoveRange(menuItem.OrderItems);
        }

        DeleteImageFileIfExists(menuItem.ImageUrl);
        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Menu item \"{menuItem.Name}\" deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> RecipeData(int id)
    {
        var menuItem = await _context.MenuItems
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null) return NotFound();

        var recipeIngredients = await _context.MenuItemIngredients
            .Include(mi => mi.InventoryItem)
            .Where(mi => mi.MenuItemId == id)
            .OrderBy(mi => mi.InventoryItem!.Name)
            .Select(mi => new
            {
                id = mi.Id,
                inventoryItemId = mi.InventoryItemId,
                name = mi.InventoryItem != null ? mi.InventoryItem.Name : "",
                category = mi.InventoryItem != null ? mi.InventoryItem.Category : "",
                unit = mi.InventoryItem != null ? mi.InventoryItem.Unit : "",
                currentStock = mi.InventoryItem != null ? mi.InventoryItem.CurrentStock : 0m,
                quantityRequired = mi.QuantityRequired
            })
            .ToListAsync();

        var invIds = recipeIngredients.Select(r => r.inventoryItemId).ToList();

        var relatedTx = await _context.StockTransactions
            .Include(st => st.InventoryItem)
            .Where(st => invIds.Contains(st.InventoryItemId))
            .OrderByDescending(st => st.CreatedAt)
            .Take(15)
            .Select(st => new
            {
                createdAt = st.CreatedAt.ToString("MMM dd, HH:mm"),
                ingredient = st.InventoryItem != null ? st.InventoryItem.Name : "",
                unit = st.InventoryItem != null ? st.InventoryItem.Unit : "",
                type = st.TransactionType,
                quantityChanged = st.QuantityChanged,
                orderId = st.OrderId,
                notes = st.Notes ?? ""
            })
            .ToListAsync();

        return Json(new
        {
            id = menuItem.Id,
            name = menuItem.Name,
            category = menuItem.Category?.Name ?? "Uncategorized",
            price = menuItem.Price,
            ingredients = recipeIngredients,
            transactions = relatedTx
        });
    }

    public async Task<IActionResult> Recipe(int? id)
    {
        if (id == null) return NotFound();

        var menuItem = await _context.MenuItems
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null) return NotFound();

        var recipeIngredients = await _context.MenuItemIngredients
            .Include(mi => mi.InventoryItem)
            .Where(mi => mi.MenuItemId == id.Value)
            .OrderBy(mi => mi.InventoryItem!.Name)
            .ToListAsync();

        var invIds = recipeIngredients.Select(r => r.InventoryItemId).ToList();

        var relatedTx = await _context.StockTransactions
            .Include(st => st.InventoryItem)
            .Where(st => invIds.Contains(st.InventoryItemId))
            .OrderByDescending(st => st.CreatedAt)
            .Take(20)
            .ToListAsync();

        var viewModel = new MenuItemRecipeViewModel
        {
            MenuItem = menuItem,
            RecipeIngredients = recipeIngredients,
            AvailableInventoryItems = await _context.InventoryItems.OrderBy(i => i.Name).ToListAsync(),
            RelatedTransactions = relatedTx
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddIngredient(int menuItemId, int inventoryItemId, decimal quantityRequired)
    {
        if (quantityRequired <= 0)
        {
            TempData["Error"] = "Quantity required must be greater than 0.";
            return RedirectToAction(nameof(Recipe), new { id = menuItemId });
        }

        var existing = await _context.MenuItemIngredients
            .FirstOrDefaultAsync(mi => mi.MenuItemId == menuItemId && mi.InventoryItemId == inventoryItemId);

        if (existing != null)
        {
            existing.QuantityRequired = quantityRequired;
        }
        else
        {
            _context.MenuItemIngredients.Add(new MenuItemIngredient
            {
                MenuItemId = menuItemId,
                InventoryItemId = inventoryItemId,
                QuantityRequired = quantityRequired
            });
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Recipe ingredient saved.";
        return RedirectToAction(nameof(Recipe), new { id = menuItemId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveIngredient(int id, int menuItemId)
    {
        var ing = await _context.MenuItemIngredients.FindAsync(id);
        if (ing != null)
        {
            _context.MenuItemIngredients.Remove(ing);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ingredient removed from recipe.";
        }

        return RedirectToAction(nameof(Recipe), new { id = menuItemId });
    }

    private async Task<List<SelectListItem>> GetCategorySelectListAsync()
    {
        return await _context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToListAsync();
    }

    private void ValidateImageFile(IFormFile? file)
    {
        if (file == null || file.Length == 0) return;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
        {
            ModelState.AddModelError(nameof(MenuItemFormViewModel.ImageFile),
                "Only .jpg, .jpeg, .png, .webp, and .gif image files are allowed.");
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError(nameof(MenuItemFormViewModel.ImageFile),
                "Image file size cannot exceed 5 MB.");
        }
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "menu");
        Directory.CreateDirectory(uploadsFolder);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/menu/{fileName}";
    }

    private void DeleteImageFileIfExists(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || imageUrl.EndsWith("placeholder.svg", StringComparison.OrdinalIgnoreCase))
            return;

        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(_environment.WebRootPath, relativePath);
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}
