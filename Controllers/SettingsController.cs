using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;

namespace RestaurantManagement.Controllers;

public class SettingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SettingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    private async Task<AppSetting> GetOrCreateSettingsAsync()
    {
        var setting = await _context.AppSettings.FirstOrDefaultAsync();
        if (setting == null)
        {
            setting = new AppSetting();
            _context.AppSettings.Add(setting);
            await _context.SaveChangesAsync();
        }
        return setting;
    }

    public async Task<IActionResult> Interface()
    {
        var setting = await GetOrCreateSettingsAsync();
        return View(setting);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Interface(AppSetting model)
    {
        var setting = await GetOrCreateSettingsAsync();

        setting.Language = string.IsNullOrWhiteSpace(model.Language) ? "en" : model.Language;
        setting.ThemeMode = model.ThemeMode == "dark" ? "dark" : "light";
        setting.AccentColor = string.IsNullOrWhiteSpace(model.AccentColor) ? "#18181B" : model.AccentColor;
        setting.UiDensity = model.UiDensity == "compact" ? "compact" : "comfortable";
        setting.ShowDishImages = model.ShowDishImages;

        await _context.SaveChangesAsync();
        TempData["Success"] = "System interface settings saved.";
        return RedirectToAction(nameof(Interface));
    }

    public async Task<IActionResult> Calculation()
    {
        var setting = await GetOrCreateSettingsAsync();
        ViewBag.Promotions = await _context.PromotionRules
            .Include(p => p.TargetCategory)
            .Include(p => p.TargetMenuItem)
            .OrderByDescending(p => p.IsActive)
            .ThenBy(p => p.Name)
            .ToListAsync();
        ViewBag.Categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync();
        ViewBag.MenuItems = await _context.MenuItems.OrderBy(m => m.Name).ToListAsync();
        return View(setting);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCalculation(AppSetting model)
    {
        var setting = await GetOrCreateSettingsAsync();

        setting.RestaurantName = string.IsNullOrWhiteSpace(model.RestaurantName) ? "BistroPOS" : model.RestaurantName.Trim();
        setting.TaxRatePercent = Math.Clamp(model.TaxRatePercent, 0m, 100m);
        setting.ServiceChargePercent = Math.Clamp(model.ServiceChargePercent, 0m, 100m);
        setting.CurrencySymbol = string.IsNullOrWhiteSpace(model.CurrencySymbol) ? "$" : model.CurrencySymbol.Trim();
        setting.OrderNumberResetTime = string.IsNullOrWhiteSpace(model.OrderNumberResetTime) ? "00:00" : model.OrderNumberResetTime.Trim();
        setting.RoundingMode = string.IsNullOrWhiteSpace(model.RoundingMode) ? "none" : model.RoundingMode;

        await _context.SaveChangesAsync();
        TempData["Success"] = "System calculation settings saved.";
        return RedirectToAction(nameof(Calculation));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePromotion(PromotionRule model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            TempData["Error"] = "Promotion name is required.";
            return RedirectToAction(nameof(Calculation));
        }

        if (model.TargetType == "All")
        {
            model.TargetCategoryId = null;
            model.TargetMenuItemId = null;
        }
        else if (model.TargetType == "Category")
        {
            model.TargetMenuItemId = null;
        }
        else if (model.TargetType == "MenuItem")
        {
            model.TargetCategoryId = null;
        }

        model.IsActive = true;
        _context.PromotionRules.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Promotion \"{model.Name}\" added.";
        return RedirectToAction(nameof(Calculation));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePromotion(int id)
    {
        var promo = await _context.PromotionRules.FindAsync(id);
        if (promo == null) return NotFound();

        promo.IsActive = !promo.IsActive;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Promotion \"{promo.Name}\" {(promo.IsActive ? "enabled" : "disabled")}.";
        return RedirectToAction(nameof(Calculation));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePromotion(int id)
    {
        var promo = await _context.PromotionRules.FindAsync(id);
        if (promo == null) return NotFound();

        _context.PromotionRules.Remove(promo);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Promotion \"{promo.Name}\" deleted.";
        return RedirectToAction(nameof(Calculation));
    }
}
