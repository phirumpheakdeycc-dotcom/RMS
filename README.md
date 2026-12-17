# Restaurant Management System (BistroPOS) — Group 7

An ASP.NET Core 8.0 MVC web application for managing restaurant categories, menu items (with image uploads), and point-of-sale (POS) orders, backed by SQL Server LocalDB and Entity Framework Core.

## Tech Stack
- **Backend:** ASP.NET Core MVC (.NET 8)
- **Database & ORM:** SQL Server LocalDB + Entity Framework Core 8 (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`)
- **Frontend:** Razor Views, HTML5, CSS3, Bootstrap 5.3, Bootstrap Icons 1.11 (CDN), Vanilla JS

## Key Features
- **Dashboard (`/`):** KPI cards for Total Revenue (served orders), Active Orders, Total Menu Items, and a Recent Orders table.
- **Categories (`/Categories`):** Full CRUD with validation and safe delete protection when menu items are linked.
- **Menu Items (`/MenuItems`):** Full CRUD, category filtering, keyword search, server-side pagination (`pageSize = 6`), availability toggle, and dish photo upload (`IFormFile` saved to `wwwroot/images/menu/` with SVG placeholder fallback).
- **Orders (`/Orders`, `/Orders/Create`):**
  - Dynamic multi-item order builder (`wwwroot/js/site.js`) with real-time line subtotals and grand total calculation, plus secure server-side total recalculation.
  - Status filter tabs (`All`, `Pending`, `Preparing`, `Ready`, `Served`, `Canceled`) with live counts.
  - Keyword search across order `#ID`, customer name/email, and table/rider.
  - View toggle between **Card Grid View** (with quick status transition buttons) and **HTML Table View**.
  - Server-side pagination (`pageSize = 6`).

## Setup & Database Migration
1. Ensure **.NET 8 SDK** (or .NET 9 SDK with .NET 8 runtime) and **SQL Server LocalDB** are installed.
2. Install the EF Core CLI tool if not already installed:
   ```bash
   dotnet tool install --global dotnet-ef --version 8.0.11
   ```
3. Apply the EF Core migrations to create and seed `RestaurantManagementDb` on LocalDB:
   ```bash
   dotnet ef database update
   ```
4. Run the application:
   ```bash
   dotnet run
   ```
5. Open your browser to the URL printed in the console (e.g., `http://localhost:5000` or `https://localhost:5001`).
