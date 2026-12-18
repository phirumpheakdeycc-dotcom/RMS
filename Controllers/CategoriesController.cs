using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;

namespace RestaurantManagement.Controllers;

[RestaurantManagement.Services.PermissionAuthorize("Menu")]
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, string? itemFilter, string sort = "order")
    {
        var allCategories = await _context.Categories
            .Include(c => c.MenuItems)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Id)
            .ToListAsync();

        // Ensure sequential DisplayOrder if any are uninitialized (0)
        if (allCategories.Any(c => c.DisplayOrder == 0))
        {
            for (var i = 0; i < allCategories.Count; i++)
            {
                allCategories[i].DisplayOrder = i + 1;
            }
            await _context.SaveChangesAsync();
        }

        ViewBag.SearchTerm = searchTerm;
        ViewBag.ItemFilter = itemFilter;
        ViewBag.Sort = sort;
        ViewBag.TotalCount = allCategories.Count;

        IEnumerable<Category> query = allCategories;

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(c =>
                c.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (c.Description != null && c.Description.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        if (itemFilter == "with_items")
        {
            query = query.Where(c => c.MenuItems.Any());
        }
        else if (itemFilter == "empty")
        {
            query = query.Where(c => !c.MenuItems.Any());
        }

        query = sort switch
        {
            "name_asc" => query.OrderBy(c => c.Name),
            "name_desc" => query.OrderByDescending(c => c.Name),
            "items_desc" => query.OrderByDescending(c => c.MenuItems.Count).ThenBy(c => c.Name),
            "items_asc" => query.OrderBy(c => c.MenuItems.Count).ThenBy(c => c.Name),
            _ => query.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
        };

        return View(query.ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int id, string direction, string? searchTerm, string? itemFilter, string sort = "order")
    {
        var categories = await _context.Categories
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Id)
            .ToListAsync();

        var index = categories.FindIndex(c => c.Id == id);
        if (index < 0) return NotFound();

        var swapIndex = direction == "up" ? index - 1 : index + 1;
        if (swapIndex >= 0 && swapIndex < categories.Count)
        {
            (categories[index], categories[swapIndex]) = (categories[swapIndex], categories[index]);
            for (var i = 0; i < categories.Count; i++)
            {
                categories[i].DisplayOrder = i + 1;
            }
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new { searchTerm, itemFilter, sort = "order" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder([FromBody] int[] orderedIds)
    {
        if (orderedIds == null || orderedIds.Length == 0)
            return BadRequest();

        var categories = await _context.Categories.ToListAsync();
        var map = categories.ToDictionary(c => c.Id);

        var order = 1;
        foreach (var id in orderedIds)
        {
            if (map.TryGetValue(id, out var cat))
            {
                cat.DisplayOrder = order++;
            }
        }

        // Keep any categories not in the filtered payload after the reordered ones
        foreach (var cat in categories.Where(c => !orderedIds.Contains(c.Id)).OrderBy(c => c.DisplayOrder))
        {
            cat.DisplayOrder = order++;
        }

        await _context.SaveChangesAsync();
        return Ok(new { success = true });
    }

    public IActionResult Create()
    {
        return View(new Category());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid)
        {
            return View(category);
        }

        var maxOrder = await _context.Categories.Select(c => (int?)c.DisplayOrder).MaxAsync() ?? 0;
        category.DisplayOrder = maxOrder + 1;

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Category \"{category.Name}\" created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        var existing = await _context.Categories.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Name = category.Name;
        existing.Description = category.Description;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Category \"{existing.Name}\" updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var category = await _context.Categories
            .Include(c => c.MenuItems)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return NotFound();

        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _context.Categories
            .Include(c => c.MenuItems)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return NotFound();

        if (category.MenuItems.Any())
        {
            TempData["Error"] = $"Cannot delete \"{category.Name}\" because it still has {category.MenuItems.Count} menu item(s). Reassign or delete those items first.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Category \"{category.Name}\" deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
