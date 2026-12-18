using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Models;

namespace RestaurantManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<DiningTable> DiningTables => Set<DiningTable>();
    public DbSet<TableZone> TableZones => Set<TableZone>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<IngredientCategory> IngredientCategories => Set<IngredientCategory>();
    public DbSet<IngredientUnit> IngredientUnits => Set<IngredientUnit>();
    public DbSet<MenuItemIngredient> MenuItemIngredients => Set<MenuItemIngredient>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();
    public DbSet<PromotionRule> PromotionRules => Set<PromotionRule>();
    public DbSet<AppRole> AppRoles => Set<AppRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<SystemLog> SystemLogs => Set<SystemLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MenuItem>()
            .HasOne(m => m.Category)
            .WithMany(c => c.MenuItems)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.Permissions)
            .HasForeignKey(rp => rp.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.MenuItem)
            .WithMany(m => m.OrderItems)
            .HasForeignKey(oi => oi.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.DiningTable)
            .WithMany()
            .HasForeignKey(o => o.DiningTableId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DiningTable>()
            .HasOne(t => t.ActiveOrder)
            .WithMany()
            .HasForeignKey(t => t.ActiveOrderId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<MenuItemIngredient>()
            .HasOne(mi => mi.MenuItem)
            .WithMany(m => m.Ingredients)
            .HasForeignKey(mi => mi.MenuItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MenuItemIngredient>()
            .HasOne(mi => mi.InventoryItem)
            .WithMany(i => i.MenuItemIngredients)
            .HasForeignKey(mi => mi.InventoryItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StockTransaction>()
            .HasOne(st => st.InventoryItem)
            .WithMany(i => i.StockTransactions)
            .HasForeignKey(st => st.InventoryItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StockTransaction>()
            .HasOne(st => st.Order)
            .WithMany()
            .HasForeignKey(st => st.OrderId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<PromotionRule>()
            .HasOne(p => p.TargetCategory)
            .WithMany()
            .HasForeignKey(p => p.TargetCategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<PromotionRule>()
            .HasOne(p => p.TargetMenuItem)
            .WithMany()
            .HasForeignKey(p => p.TargetMenuItemId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<AppSetting>().HasData(new AppSetting
        {
            Id = 1,
            Language = "en",
            ThemeMode = "light",
            AccentColor = "#18181B",
            UiDensity = "comfortable",
            ShowDishImages = true,
            RestaurantName = "BistroPOS",
            TaxRatePercent = 10.00m,
            ServiceChargePercent = 0.00m,
            CurrencySymbol = "$",
            OrderNumberResetTime = "00:00",
            RoundingMode = "none"
        });

        // Seed 4 Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Appetizers", Description = "Light starters, crispy bites, and sharing plates.", DisplayOrder = 1 },
            new Category { Id = 2, Name = "Main Courses", Description = "Signature grilled dishes, pastas, and chef specials.", DisplayOrder = 2 },
            new Category { Id = 3, Name = "Desserts", Description = "House-made pastries, cakes, and sweet treats.", DisplayOrder = 3 },
            new Category { Id = 4, Name = "Beverages", Description = "Freshly brewed coffees, artisanal teas, and cold drinks.", DisplayOrder = 4 }
        );

        // Seed 10 MenuItems
        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem { Id = 1, Name = "Crispy Calamari", Description = "Lightly breaded squid rings served with garlic aioli and lemon.", Price = 9.50m, IsAvailable = true, CategoryId = 1 },
            new MenuItem { Id = 2, Name = "Bruschetta Trio", Description = "Toasted sourdough topped with heirloom tomato, basil, and balsamic glaze.", Price = 7.75m, IsAvailable = true, CategoryId = 1 },
            new MenuItem { Id = 3, Name = "Truffle Parmesan Fries", Description = "Hand-cut fries tossed in white truffle oil, parmesan, and parsley.", Price = 6.50m, IsAvailable = true, CategoryId = 1 },
            new MenuItem { Id = 4, Name = "Grilled Ribeye Steak", Description = "12oz prime ribeye with roasted garlic butter and seasonal vegetables.", Price = 28.90m, IsAvailable = true, CategoryId = 2 },
            new MenuItem { Id = 5, Name = "Pan-Seared Salmon", Description = "Atlantic salmon fillet with herb risotto and lemon-caper sauce.", Price = 22.50m, IsAvailable = true, CategoryId = 2 },
            new MenuItem { Id = 6, Name = "Wagyu Smash Burger", Description = "Double Wagyu patty, aged cheddar, caramelized onions, and brioche bun.", Price = 16.95m, IsAvailable = true, CategoryId = 2 },
            new MenuItem { Id = 7, Name = "Classic Tiramisu", Description = "Espresso-soaked ladyfingers layered with mascarpone cream and cocoa.", Price = 8.25m, IsAvailable = true, CategoryId = 3 },
            new MenuItem { Id = 8, Name = "Molten Lava Cake", Description = "Warm dark chocolate cake with a molten center and vanilla gelato.", Price = 8.95m, IsAvailable = true, CategoryId = 3 },
            new MenuItem { Id = 9, Name = "Iced Matcha Latte", Description = "Ceremonial-grade matcha whisked with oat milk over crystal ice.", Price = 5.50m, IsAvailable = true, CategoryId = 4 },
            new MenuItem { Id = 10, Name = "Sparkling Yuzu Lemonade", Description = "Refreshing Japanese yuzu citrus with sparkling mineral water and mint.", Price = 4.75m, IsAvailable = true, CategoryId = 4 }
        );

        // Seed 8 Sample Orders across all 5 statuses (with Subtotal, Tax 10%, TotalAmount)
        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                CustomerName = "Sophia Chen",
                CustomerEmail = "sophia.chen@example.com",
                OrderType = OrderType.DineIn,
                DiningTableId = 4,
                TableOrRider = "T-04",
                Priority = OrderPriority.High,
                Status = OrderStatus.Pending,
                OrderDate = new DateTime(2026, 12, 4, 18, 10, 0),
                DailyOrderNumber = 1,
                IsPaid = true,
                Subtotal = 47.90m,
                DiscountPercent = 0m,
                DiscountAmount = 0m,
                TaxAmount = 4.79m,
                TotalAmount = 52.69m
            },
            new Order
            {
                Id = 2,
                CustomerName = "Marcus Vance",
                CustomerEmail = "marcus.v@example.com",
                OrderType = OrderType.Delivery,
                TableOrRider = "Rider #12 (Alex)",
                Priority = OrderPriority.High,
                Status = OrderStatus.Preparing,
                OrderDate = new DateTime(2026, 12, 4, 17, 55, 0),
                DailyOrderNumber = 2,
                IsPaid = true,
                Subtotal = 32.00m,
                DiscountPercent = 0m,
                DiscountAmount = 0m,
                TaxAmount = 3.20m,
                TotalAmount = 35.20m
            },
            new Order
            {
                Id = 3,
                CustomerName = "Elena Rostova",
                CustomerEmail = "elena.r@example.com",
                OrderType = OrderType.Takeaway,
                TableOrRider = "Self",
                Priority = OrderPriority.Medium,
                Status = OrderStatus.Ready,
                OrderDate = new DateTime(2026, 12, 4, 17, 40, 0),
                DailyOrderNumber = 3,
                IsPaid = true,
                Subtotal = 22.45m,
                DiscountPercent = 0m,
                DiscountAmount = 0m,
                TaxAmount = 2.25m,
                TotalAmount = 24.70m
            },
            new Order
            {
                Id = 4,
                CustomerName = "Liam O'Connor",
                CustomerEmail = "liam.oc@example.com",
                OrderType = OrderType.DineIn,
                DiningTableId = 9,
                TableOrRider = "T-09",
                Priority = OrderPriority.Medium,
                Status = OrderStatus.Served,
                OrderDate = new DateTime(2026, 12, 4, 17, 15, 0),
                DailyOrderNumber = 4,
                IsPaid = true,
                Subtotal = 57.90m,
                DiscountPercent = 0m,
                DiscountAmount = 0m,
                TaxAmount = 5.79m,
                TotalAmount = 63.69m
            },
            new Order
            {
                Id = 5,
                CustomerName = "Nadia Patel",
                CustomerEmail = "nadia.p@example.com",
                OrderType = OrderType.DineIn,
                DiningTableId = 2,
                TableOrRider = "T-02",
                Priority = OrderPriority.Low,
                Status = OrderStatus.Served,
                OrderDate = new DateTime(2026, 12, 4, 16, 45, 0),
                DailyOrderNumber = 5,
                IsPaid = true,
                Subtotal = 28.50m,
                DiscountPercent = 0m,
                DiscountAmount = 0m,
                TaxAmount = 2.85m,
                TotalAmount = 31.35m
            },
            new Order
            {
                Id = 6,
                CustomerName = "Daniel Kim",
                CustomerEmail = "daniel.kim@example.com",
                OrderType = OrderType.Delivery,
                TableOrRider = "Rider #07 (Sam)",
                Priority = OrderPriority.Low,
                Status = OrderStatus.Canceled,
                OrderDate = new DateTime(2026, 12, 4, 16, 20, 0),
                DailyOrderNumber = 6,
                IsPaid = false,
                Subtotal = 16.95m,
                DiscountPercent = 0m,
                DiscountAmount = 0m,
                TaxAmount = 1.70m,
                TotalAmount = 18.65m
            },
            new Order
            {
                Id = 7,
                CustomerName = "Hannah Brooks",
                CustomerEmail = "hannah.b@example.com",
                OrderType = OrderType.DineIn,
                DiningTableId = 5,
                TableOrRider = "T-05",
                Priority = OrderPriority.High,
                Status = OrderStatus.Preparing,
                OrderDate = new DateTime(2026, 12, 4, 18, 05, 0),
                DailyOrderNumber = 7,
                IsPaid = true,
                Subtotal = 38.40m,
                DiscountPercent = 0m,
                DiscountAmount = 0m,
                TaxAmount = 3.84m,
                TotalAmount = 42.24m
            },
            new Order
            {
                Id = 8,
                CustomerName = "Omar Farooq",
                CustomerEmail = "omar.f@example.com",
                OrderType = OrderType.Takeaway,
                TableOrRider = "Self",
                Priority = OrderPriority.Medium,
                Status = OrderStatus.Pending,
                OrderDate = new DateTime(2026, 12, 4, 18, 22, 0),
                DailyOrderNumber = 8,
                IsPaid = false,
                Subtotal = 25.20m,
                DiscountPercent = 0m,
                DiscountAmount = 0m,
                TaxAmount = 2.52m,
                TotalAmount = 27.72m
            }
        );

        // Seed 10 Dining Tables
        modelBuilder.Entity<DiningTable>().HasData(
            new DiningTable { Id = 1, TableNumber = "T-01", Seats = 2, Zone = "Window", Status = TableStatus.Available },
            new DiningTable { Id = 2, TableNumber = "T-02", Seats = 2, Zone = "Window", Status = TableStatus.Available },
            new DiningTable { Id = 3, TableNumber = "T-03", Seats = 4, Zone = "Main Hall", Status = TableStatus.Available },
            new DiningTable { Id = 4, TableNumber = "T-04", Seats = 4, Zone = "Main Hall", Status = TableStatus.Occupied, ActiveOrderId = 1 },
            new DiningTable { Id = 5, TableNumber = "T-05", Seats = 4, Zone = "Main Hall", Status = TableStatus.Occupied, ActiveOrderId = 7 },
            new DiningTable { Id = 6, TableNumber = "T-06", Seats = 6, Zone = "Main Hall", Status = TableStatus.Available },
            new DiningTable { Id = 7, TableNumber = "T-07", Seats = 6, Zone = "Main Hall", Status = TableStatus.Available },
            new DiningTable { Id = 8, TableNumber = "T-08", Seats = 2, Zone = "Patio", Status = TableStatus.Reserved },
            new DiningTable { Id = 9, TableNumber = "T-09", Seats = 4, Zone = "Patio", Status = TableStatus.Available },
            new DiningTable { Id = 10, TableNumber = "T-10", Seats = 6, Zone = "Patio", Status = TableStatus.Available }
        );

        // Seed OrderItems
        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, MenuItemId = 4, Quantity = 1, UnitPrice = 28.90m },
            new OrderItem { Id = 2, OrderId = 1, MenuItemId = 1, Quantity = 2, UnitPrice = 9.50m },
            new OrderItem { Id = 3, OrderId = 2, MenuItemId = 5, Quantity = 1, UnitPrice = 22.50m },
            new OrderItem { Id = 4, OrderId = 2, MenuItemId = 1, Quantity = 1, UnitPrice = 9.50m },
            new OrderItem { Id = 5, OrderId = 3, MenuItemId = 6, Quantity = 1, UnitPrice = 16.95m },
            new OrderItem { Id = 6, OrderId = 3, MenuItemId = 9, Quantity = 1, UnitPrice = 5.50m },
            new OrderItem { Id = 7, OrderId = 4, MenuItemId = 4, Quantity = 1, UnitPrice = 28.90m },
            new OrderItem { Id = 8, OrderId = 4, MenuItemId = 5, Quantity = 1, UnitPrice = 22.50m },
            new OrderItem { Id = 9, OrderId = 4, MenuItemId = 3, Quantity = 1, UnitPrice = 6.50m },
            new OrderItem { Id = 10, OrderId = 5, MenuItemId = 2, Quantity = 2, UnitPrice = 7.75m },
            new OrderItem { Id = 11, OrderId = 5, MenuItemId = 7, Quantity = 1, UnitPrice = 8.25m },
            new OrderItem { Id = 12, OrderId = 5, MenuItemId = 10, Quantity = 1, UnitPrice = 4.75m },
            new OrderItem { Id = 13, OrderId = 6, MenuItemId = 6, Quantity = 1, UnitPrice = 16.95m },
            new OrderItem { Id = 14, OrderId = 7, MenuItemId = 4, Quantity = 1, UnitPrice = 28.90m },
            new OrderItem { Id = 15, OrderId = 7, MenuItemId = 1, Quantity = 1, UnitPrice = 9.50m },
            new OrderItem { Id = 16, OrderId = 8, MenuItemId = 6, Quantity = 1, UnitPrice = 16.95m },
            new OrderItem { Id = 17, OrderId = 8, MenuItemId = 7, Quantity = 1, UnitPrice = 8.25m }
        );
    }
}
