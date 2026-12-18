using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Services;

namespace RestaurantManagement.Controllers;

[PermissionAuthorize("Logs")]
public class LogsController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int PageSize = 15;

    public LogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? module,
        string? searchTerm,
        DateTime? fromDate,
        DateTime? toDate,
        string sortBy = "newest",
        int page = 1)
    {
        if (page < 1) page = 1;

        var query = _context.SystemLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(module))
        {
            query = query.Where(l => l.Module == module);
        }

        if (fromDate.HasValue)
        {
            var start = fromDate.Value.Date;
            query = query.Where(l => l.Timestamp >= start);
        }

        if (toDate.HasValue)
        {
            var end = toDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(l => l.Timestamp <= end);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(l =>
                l.Username.Contains(term) ||
                l.Action.Contains(term) ||
                l.Details.Contains(term) ||
                l.Module.Contains(term));
        }

        query = sortBy == "oldest"
            ? query.OrderBy(l => l.Timestamp)
            : query.OrderByDescending(l => l.Timestamp);

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages) page = totalPages;

        var logs = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        ViewBag.Module = module;
        ViewBag.SearchTerm = searchTerm;
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
        ViewBag.SortBy = sortBy;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalCount = totalCount;
        ViewBag.PageSize = PageSize;
        ViewBag.Modules = await _context.SystemLogs
            .Select(l => l.Module)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();

        return View(logs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearLogs()
    {
        var count = await _context.SystemLogs.ExecuteDeleteAsync();
        await AuditLogger.LogAsync(_context, HttpContext, "Logs", "LogsCleared", $"Cleared {count} previous log entries.");
        TempData["Success"] = $"Cleared {count} log entries.";
        return RedirectToAction(nameof(Index));
    }
}
