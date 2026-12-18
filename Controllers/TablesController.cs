using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;

namespace RestaurantManagement.Controllers;

[RestaurantManagement.Services.PermissionAuthorize("Tables")]
public class TablesController : Controller
{
    private readonly ApplicationDbContext _context;

    public TablesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? zone, TableStatus? status, int? minSeats, string sort = "number")
    {
        var allTables = await _context.DiningTables
            .Include(t => t.ActiveOrder)
            .ToListAsync();

        var zones = allTables.Select(t => t.Zone).Distinct().OrderBy(z => z).ToList();

        ViewBag.Zones = zones;
        ViewBag.SelectedZone = zone;
        ViewBag.SelectedStatus = status;
        ViewBag.MinSeats = minSeats;
        ViewBag.Sort = sort;

        ViewBag.TotalCount = allTables.Count;
        ViewBag.AvailableCount = allTables.Count(t => t.Status == TableStatus.Available);
        ViewBag.OccupiedCount = allTables.Count(t => t.Status == TableStatus.Occupied);
        ViewBag.ReservedCount = allTables.Count(t => t.Status == TableStatus.Reserved);

        var query = allTables.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(zone))
        {
            query = query.Where(t => t.Zone == zone);
        }

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (minSeats.HasValue && minSeats.Value > 0)
        {
            query = query.Where(t => t.Seats >= minSeats.Value);
        }

        query = sort switch
        {
            "available_first" => query
                .OrderBy(t => t.Status == TableStatus.Available ? 0 : t.Status == TableStatus.Reserved ? 1 : 2)
                .ThenBy(t => t.TableNumber),
            "occupied_first" => query
                .OrderBy(t => t.Status == TableStatus.Occupied ? 0 : t.Status == TableStatus.Reserved ? 1 : 2)
                .ThenBy(t => t.TableNumber),
            "seats_asc" => query.OrderBy(t => t.Seats).ThenBy(t => t.TableNumber),
            "seats_desc" => query.OrderByDescending(t => t.Seats).ThenBy(t => t.TableNumber),
            _ => query.OrderBy(t => t.TableNumber)
        };

        return View(query.ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, TableStatus newStatus, string? zone, TableStatus? status, int? minSeats, string sort = "number")
    {
        var table = await _context.DiningTables.FindAsync(id);
        if (table == null) return NotFound();

        table.Status = newStatus;
        if (newStatus != TableStatus.Occupied)
        {
            table.ActiveOrderId = null;
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Table {table.TableNumber} marked as {table.Status}.";
        return RedirectToAction(nameof(Index), new { zone, status, minSeats, sort });
    }

    public async Task<IActionResult> Manage(string? searchTerm, string? zone, string sort = "number")
    {
        var allTables = await _context.DiningTables
            .Include(t => t.ActiveOrder)
            .ToListAsync();

        var tableZones = await _context.TableZones
            .OrderBy(z => z.Name)
            .ToListAsync();

        var zones = tableZones.Select(z => z.Name)
            .Union(allTables.Select(t => t.Zone))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(z => z)
            .ToList();

        IEnumerable<DiningTable> query = allTables;

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(t =>
                t.TableNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.Zone.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(zone))
        {
            query = query.Where(t => t.Zone == zone);
        }

        query = sort switch
        {
            "zone" => query.OrderBy(t => t.Zone).ThenBy(t => t.TableNumber),
            "seats_asc" => query.OrderBy(t => t.Seats).ThenBy(t => t.TableNumber),
            "seats_desc" => query.OrderByDescending(t => t.Seats).ThenBy(t => t.TableNumber),
            _ => query.OrderBy(t => t.TableNumber)
        };

        ViewBag.SearchTerm = searchTerm;
        ViewBag.SelectedZone = zone;
        ViewBag.Sort = sort;
        ViewBag.Zones = zones;
        ViewBag.TableZones = tableZones;

        return View(query.ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTable(string zone, string tableNumber, int seats)
    {
        var num = (tableNumber ?? string.Empty).Trim();
        var z = (zone ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(z) || string.IsNullOrWhiteSpace(num) || seats < 1 || seats > 20)
        {
            TempData["Error"] = "Please select a zone and enter a valid table number and seat count (1–20).";
            return RedirectToAction(nameof(Manage));
        }

        var exists = await _context.DiningTables.AnyAsync(t => t.TableNumber.ToLower() == num.ToLower());
        if (exists)
        {
            TempData["Error"] = $"Table \"{num}\" already exists.";
            return RedirectToAction(nameof(Manage));
        }

        _context.DiningTables.Add(new DiningTable
        {
            TableNumber = num,
            Zone = z,
            Seats = seats,
            Status = TableStatus.Available
        });

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Table \"{num}\" added to {z}.";
        return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTable(int id, string zone, string tableNumber, int seats)
    {
        var num = (tableNumber ?? string.Empty).Trim();
        var z = (zone ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(z) || string.IsNullOrWhiteSpace(num) || seats < 1 || seats > 20)
        {
            TempData["Error"] = "Please enter valid table details.";
            return RedirectToAction(nameof(Manage));
        }

        var table = await _context.DiningTables.FindAsync(id);
        if (table == null) return NotFound();

        var duplicate = await _context.DiningTables.AnyAsync(t => t.Id != id && t.TableNumber.ToLower() == num.ToLower());
        if (duplicate)
        {
            TempData["Error"] = $"Another table already uses \"{num}\".";
            return RedirectToAction(nameof(Manage));
        }

        table.TableNumber = num;
        table.Zone = z;
        table.Seats = seats;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Table \"{table.TableNumber}\" updated.";
        return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTable(int id)
    {
        var table = await _context.DiningTables.FindAsync(id);
        if (table == null) return NotFound();

        if (table.Status == TableStatus.Occupied || table.ActiveOrderId != null)
        {
            TempData["Error"] = $"Cannot delete table \"{table.TableNumber}\" while it is occupied.";
            return RedirectToAction(nameof(Manage));
        }

        var linkedOrders = await _context.Orders.Where(o => o.DiningTableId == id).ToListAsync();
        foreach (var ord in linkedOrders)
        {
            ord.DiningTableId = null;
        }

        _context.DiningTables.Remove(table);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Table \"{table.TableNumber}\" deleted.";
        return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateZone(string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            TempData["Error"] = "Zone name is required.";
            return RedirectToAction(nameof(Manage));
        }

        var exists = await _context.TableZones.AnyAsync(z => z.Name.ToLower() == trimmed.ToLower());
        if (exists)
        {
            TempData["Error"] = $"Zone \"{trimmed}\" already exists.";
            return RedirectToAction(nameof(Manage));
        }

        _context.TableZones.Add(new TableZone { Name = trimmed });
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Zone \"{trimmed}\" added.";
        return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditZone(int id, string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            TempData["Error"] = "Zone name is required.";
            return RedirectToAction(nameof(Manage));
        }

        var zone = await _context.TableZones.FindAsync(id);
        if (zone == null) return NotFound();

        var oldName = zone.Name;
        zone.Name = trimmed;

        var tablesToUpdate = await _context.DiningTables.Where(t => t.Zone == oldName).ToListAsync();
        foreach (var t in tablesToUpdate)
        {
            t.Zone = trimmed;
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Zone \"{oldName}\" renamed to \"{trimmed}\".";
        return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteZone(int id)
    {
        var zone = await _context.TableZones.FindAsync(id);
        if (zone == null) return NotFound();

        var inUse = await _context.DiningTables.AnyAsync(t => t.Zone == zone.Name);
        if (inUse)
        {
            TempData["Error"] = $"Cannot delete zone \"{zone.Name}\" because tables are assigned to it.";
            return RedirectToAction(nameof(Manage));
        }

        _context.TableZones.Remove(zone);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Zone \"{zone.Name}\" deleted.";
        return RedirectToAction(nameof(Manage));
    }
}
