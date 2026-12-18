using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;

namespace RestaurantManagement.Controllers;

[RestaurantManagement.Services.PermissionAuthorize("Settings")]
public class SettingsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public SettingsController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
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
    public async Task<IActionResult> Interface(AppSetting model, IFormFile? logoFile, bool removeLogo = false)
    {
        var setting = await GetOrCreateSettingsAsync();

        setting.RestaurantName = string.IsNullOrWhiteSpace(model.RestaurantName) ? "BistroPOS" : model.RestaurantName.Trim();
        setting.Language = string.IsNullOrWhiteSpace(model.Language) ? "en" : model.Language;
        setting.ThemeMode = model.ThemeMode == "dark" ? "dark" : "light";
        setting.AccentColor = string.IsNullOrWhiteSpace(model.AccentColor) ? "#18181B" : model.AccentColor;
        setting.UiDensity = model.UiDensity == "compact" ? "compact" : "comfortable";
        setting.ShowDishImages = model.ShowDishImages;
        setting.SeasonTheme = string.IsNullOrWhiteSpace(model.SeasonTheme) ? "none" : model.SeasonTheme.Trim();
        setting.CallVoiceGender = model.CallVoiceGender == "man" ? "man" : "woman";
        setting.CallVoiceLanguage = string.IsNullOrWhiteSpace(model.CallVoiceLanguage) ? "en-US" : model.CallVoiceLanguage.Trim();

        if (removeLogo)
        {
            setting.LogoUrl = null;
        }

        if (logoFile != null && logoFile.Length > 0)
        {
            var ext = Path.GetExtension(logoFile.FileName).ToLowerInvariant();
            var allowed = new[] { ".png", ".jpg", ".jpeg", ".webp", ".svg" };
            if (!allowed.Contains(ext))
            {
                TempData["Error"] = "Logo must be PNG, JPG, WEBP, or SVG.";
                return RedirectToAction(nameof(Interface));
            }
            if (logoFile.Length > 2 * 1024 * 1024)
            {
                TempData["Error"] = "Logo file size must be under 2 MB.";
                return RedirectToAction(nameof(Interface));
            }

            var logoDir = Path.Combine(_env.WebRootPath, "images", "logo");
            Directory.CreateDirectory(logoDir);
            var fileName = $"logo_{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(logoDir, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await logoFile.CopyToAsync(stream);

            setting.LogoUrl = $"/images/logo/{fileName}";
        }

        await _context.SaveChangesAsync();
        await RestaurantManagement.Services.AuditLogger.LogAsync(_context, HttpContext, "Settings", "InterfaceUpdated", $"Updated interface (Lang={setting.Language}, Theme={setting.ThemeMode}, Season={setting.SeasonTheme}).");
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

        setting.TaxRatePercent = Math.Clamp(model.TaxRatePercent, 0m, 100m);
        setting.ServiceChargePercent = Math.Clamp(model.ServiceChargePercent, 0m, 100m);
        setting.CurrencySymbol = string.IsNullOrWhiteSpace(model.CurrencySymbol) ? "$" : model.CurrencySymbol.Trim();
        setting.ExchangeRate = model.ExchangeRate > 0m ? Math.Clamp(model.ExchangeRate, 0.0001m, 1000000m) : 1.0000m;
        setting.OrderNumberResetTime = string.IsNullOrWhiteSpace(model.OrderNumberResetTime) ? "00:00" : model.OrderNumberResetTime.Trim();
        setting.RoundingMode = "none";

        await _context.SaveChangesAsync();
        await RestaurantManagement.Services.AuditLogger.LogAsync(_context, HttpContext, "Settings", "CalculationUpdated", $"Updated calculation (Currency={setting.CurrencySymbol}, Rate={setting.ExchangeRate}, Tax={setting.TaxRatePercent}%).");
        TempData["Success"] = "System calculation settings saved.";
        return RedirectToAction(nameof(Calculation));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetOrderNumberNow()
    {
        var setting = await GetOrCreateSettingsAsync();
        setting.OrderNumberResetAt = DateTime.Now;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Daily order number reset to #01.";
        return RedirectToAction(nameof(Calculation));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePromotion(PromotionRule model, int[]? selectedCategoryIds, int[]? selectedMenuItemIds)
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
            model.TargetCategoryIds = null;
            model.TargetMenuItemIds = null;
        }
        else if (model.TargetType == "Category")
        {
            var catIds = (selectedCategoryIds ?? Array.Empty<int>()).Where(id => id > 0).Distinct().ToList();
            if (!catIds.Any() && model.TargetCategoryId.HasValue)
            {
                catIds.Add(model.TargetCategoryId.Value);
            }
            if (!catIds.Any())
            {
                TempData["Error"] = "Please select at least one category.";
                return RedirectToAction(nameof(Calculation));
            }
            model.TargetCategoryIds = string.Join(",", catIds);
            model.TargetCategoryId = catIds.First();
            model.TargetMenuItemId = null;
            model.TargetMenuItemIds = null;
        }
        else if (model.TargetType == "MenuItem")
        {
            var itemIds = (selectedMenuItemIds ?? Array.Empty<int>()).Where(id => id > 0).Distinct().ToList();
            if (!itemIds.Any() && model.TargetMenuItemId.HasValue)
            {
                itemIds.Add(model.TargetMenuItemId.Value);
            }
            if (!itemIds.Any())
            {
                TempData["Error"] = "Please select at least one menu item.";
                return RedirectToAction(nameof(Calculation));
            }
            model.TargetMenuItemIds = string.Join(",", itemIds);
            model.TargetMenuItemId = itemIds.First();
            model.TargetCategoryId = null;
            model.TargetCategoryIds = null;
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
