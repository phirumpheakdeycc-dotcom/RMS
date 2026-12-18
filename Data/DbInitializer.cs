using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Models;

namespace RestaurantManagement.Data;

public static class DbInitializer
{
    public static async Task SeedFastFoodMenuAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        // Always ensure default Roles, Permissions & Users exist
        await SeedUsersAndRolesAsync(context);

        // 1. Seed Categories (only if fast-food catalog hasn't been seeded yet)
        if (!await context.Categories.AnyAsync(c => c.Name == "Burgers"))
        {
            var categorySeeds = new List<(string Name, string Description)>
            {
                ("Burgers", "Chargrilled beef and crispy chicken burgers served on toasted buns."),
                ("Fried Chicken", "Signature golden crispy fried chicken, wings, tenders, and popcorn bites."),
                ("Combos & Value Meals", "Complete meal boxes and family buckets paired with fries and drinks."),
                ("Sides & Snacks", "Crispy fries, onion rings, mozzarella sticks, mashed potatoes, and coleslaw."),
                ("Drinks", "Chilled sodas, iced teas, iced coffee, bottled water, and thick milkshakes."),
                ("Desserts", "Soft-serve cones, sundaes, warm apple pies, and fudgy brownies."),
                ("Sauces & Add-ons", "Signature dipping sauces and extra toppings.")
            };

            var existingCategories = await context.Categories.ToListAsync();
            var categoryMap = existingCategories.ToDictionary(c => c.Name, c => c, StringComparer.OrdinalIgnoreCase);
            var nextCatOrder = existingCategories.Select(c => (int?)c.DisplayOrder).Max() ?? 0;

            foreach (var (name, description) in categorySeeds)
            {
                if (!categoryMap.ContainsKey(name))
                {
                    nextCatOrder++;
                    var category = new Category
                    {
                        Name = name,
                        Description = description,
                        DisplayOrder = nextCatOrder
                    };
                    context.Categories.Add(category);
                    categoryMap[name] = category;
                }
            }

            await context.SaveChangesAsync();

            var menuSeeds = new List<(string Category, string Name, decimal Price, string Description)>
            {
                // Burgers
                ("Burgers", "Classic Cheeseburger", 4.50m, "Beef patty, cheddar cheese, lettuce, tomato, pickles, house sauce"),
                ("Burgers", "Double Bacon Burger", 6.50m, "Two beef patties, crispy bacon, cheddar cheese, BBQ mayo"),
                ("Burgers", "Spicy Crispy Chicken Burger", 4.75m, "Crispy spicy chicken fillet, lettuce, garlic mayo, pickles"),
                ("Burgers", "BBQ Beef Burger", 5.25m, "Beef patty, onion rings, cheddar cheese, smoky BBQ sauce"),
                ("Burgers", "Mushroom Swiss Burger", 5.50m, "Beef patty, sautéed mushrooms, melted Swiss cheese"),

                // Fried Chicken
                ("Fried Chicken", "Original Crispy Chicken (2 pcs)", 4.25m, "Two pieces of signature golden crispy fried chicken"),
                ("Fried Chicken", "Original Crispy Chicken (3 pcs)", 6.00m, "Three pieces of signature golden crispy fried chicken"),
                ("Fried Chicken", "Spicy Wings (6 pcs)", 4.50m, "Six spicy glazed crispy chicken wings"),
                ("Fried Chicken", "Spicy Wings (12 pcs)", 8.50m, "Twelve spicy glazed crispy chicken wings"),
                ("Fried Chicken", "Chicken Tenders (4 pcs)", 4.50m, "Four crispy golden chicken breast strips"),
                ("Fried Chicken", "Popcorn Chicken", 3.50m, "Bite-sized crispy seasoned chicken pieces"),

                // Combos & Value Meals
                ("Combos & Value Meals", "Single Burger Combo", 6.75m, "Classic Cheeseburger, Regular French Fries, and a Regular Drink"),
                ("Combos & Value Meals", "Crispy Chicken Box", 6.50m, "2 pcs Original Crispy Chicken, Regular Fries, Coleslaw, and a Regular Drink"),
                ("Combos & Value Meals", "Family Feast Bucket", 18.50m, "8 pcs Original Crispy Chicken, 2 Large French Fries, and 4 Regular Drinks"),

                // Sides & Snacks
                ("Sides & Snacks", "French Fries (Regular)", 2.00m, "Crispy golden shoestring fries"),
                ("Sides & Snacks", "French Fries (Large)", 2.75m, "Large portion of crispy golden shoestring fries"),
                ("Sides & Snacks", "Cheese Fries", 3.25m, "Crispy fries topped with warm cheddar cheese sauce"),
                ("Sides & Snacks", "Onion Rings", 2.75m, "Crispy battered onion rings"),
                ("Sides & Snacks", "Mozzarella Sticks (5 pcs)", 3.50m, "Deep-fried breaded mozzarella cheese sticks"),
                ("Sides & Snacks", "Mashed Potatoes with Gravy", 2.50m, "Creamy mashed potatoes topped with savory brown gravy"),
                ("Sides & Snacks", "Coleslaw", 1.75m, "Fresh shredded cabbage and carrots in creamy dressing"),

                // Drinks
                ("Drinks", "Cola", 1.50m, "Chilled classic cola"),
                ("Drinks", "Lemon-Lime Soda", 1.50m, "Refreshing citrus soda"),
                ("Drinks", "Iced Lemon Tea", 1.75m, "Freshly brewed sweet iced lemon tea"),
                ("Drinks", "Iced Milk Coffee", 2.00m, "Rich iced coffee with sweetened condensed milk"),
                ("Drinks", "Bottled Water", 1.00m, "Purified drinking water (500ml)"),
                ("Drinks", "Strawberry Milkshake", 3.25m, "Creamy vanilla soft-serve blended with strawberry syrup"),
                ("Drinks", "Chocolate Milkshake", 3.25m, "Creamy vanilla soft-serve blended with rich chocolate syrup"),

                // Desserts
                ("Desserts", "Soft Serve Ice Cream Cone", 1.25m, "Classic creamy vanilla soft serve in a crispy cone"),
                ("Desserts", "Chocolate Sundae", 2.25m, "Vanilla soft serve topped with rich chocolate fudge"),
                ("Desserts", "Apple Pie", 1.75m, "Warm crispy turnover filled with spiced cinnamon apples"),
                ("Desserts", "Brownie Bite", 2.00m, "Warm fudgy chocolate brownie square"),

                // Sauces & Add-ons
                ("Sauces & Add-ons", "Garlic Mayo", 0.50m, "Creamy roasted garlic mayonnaise dip"),
                ("Sauces & Add-ons", "Spicy Chili Sauce", 0.50m, "House spicy chili dipping sauce"),
                ("Sauces & Add-ons", "BBQ Sauce", 0.50m, "Smoky sweet barbecue dipping sauce"),
                ("Sauces & Add-ons", "Honey Mustard", 0.50m, "Tangy sweet honey mustard dip"),
                ("Sauces & Add-ons", "Extra Cheese Slice", 0.75m, "Add one slice of cheddar cheese")
            };

            var existingMenuNames = (await context.MenuItems
                .Select(m => m.Name)
                .ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var nextMenuOrder = await context.MenuItems.Select(m => (int?)m.DisplayOrder).MaxAsync() ?? 0;

            foreach (var (categoryName, name, price, description) in menuSeeds)
            {
                if (existingMenuNames.Contains(name))
                    continue;

                nextMenuOrder++;
                var category = categoryMap[categoryName];
                context.MenuItems.Add(new MenuItem
                {
                    Name = name,
                    Description = description,
                    Price = price,
                    IsAvailable = true,
                    CategoryId = category.Id,
                    DisplayOrder = nextMenuOrder
                });
                existingMenuNames.Add(name);
            }

            await context.SaveChangesAsync();
        }

        // 2. Seed InventoryItems (idempotent by Name)
        await SeedInventoryAndRecipesAsync(context);

        // 3. Sync ItemStatus for existing non-Pending orders if all their items are still Pending
        var ordersToSync = await context.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Ready || o.Status == OrderStatus.Served)
            .ToListAsync();

        var syncedAny = false;
        foreach (var ord in ordersToSync)
        {
            if (ord.OrderItems.Any() && ord.OrderItems.All(i => i.ItemStatus == OrderItemStatus.Pending))
            {
                var target = ord.Status switch
                {
                    OrderStatus.Preparing => OrderItemStatus.Preparing,
                    OrderStatus.Ready => OrderItemStatus.Ready,
                    OrderStatus.Served => OrderItemStatus.Served,
                    _ => OrderItemStatus.Pending
                };
                foreach (var item in ord.OrderItems)
                {
                    item.ItemStatus = target;
                }
                syncedAny = true;
            }
        }
        if (syncedAny)
        {
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedInventoryAndRecipesAsync(ApplicationDbContext context)
    {
        var inventorySeeds = new List<(string Name, string Category, string Unit, decimal Stock, decimal Par, decimal Cost)>
        {
            // Proteins & Meats
            ("Beef Patty", "Proteins & Meats", "pcs", 300m, 100m, 1.10m),
            ("Crispy Chicken Piece", "Proteins & Meats", "pcs", 400m, 150m, 0.95m),
            ("Crispy Chicken Fillet", "Proteins & Meats", "pcs", 200m, 80m, 1.25m),
            ("Chicken Wings", "Proteins & Meats", "kg", 40m, 15m, 4.50m),
            ("Chicken Tenders", "Proteins & Meats", "kg", 25m, 10m, 5.20m),
            ("Bacon Strips", "Proteins & Meats", "packs", 30m, 10m, 6.00m),

            // Buns & Breads
            ("Sesame Burger Bun", "Buns & Breads", "pcs", 300m, 120m, 0.35m),
            ("Brioche Bun", "Buns & Breads", "pcs", 150m, 60m, 0.50m),

            // Frozen Sides & Desserts
            ("French Fries", "Frozen Sides", "kg", 80m, 30m, 2.40m),
            ("Onion Rings", "Frozen Sides", "kg", 25m, 10m, 3.20m),
            ("Mozzarella Sticks", "Frozen Sides", "pcs", 250m, 100m, 0.30m),
            ("Apple Pie", "Frozen Sides", "pcs", 80m, 25m, 0.55m),
            ("Brownie Bite", "Frozen Sides", "pcs", 80m, 25m, 0.65m),

            // Dairy & Cheese
            ("Cheddar Cheese Slice", "Dairy & Cheese", "slices", 500m, 200m, 0.20m),
            ("Swiss Cheese Slice", "Dairy & Cheese", "slices", 200m, 80m, 0.25m),
            ("Cheese Sauce", "Dairy & Cheese", "kg", 15m, 5m, 4.80m),
            ("Soft Serve Ice Cream Mix", "Dairy & Cheese", "liters", 40m, 15m, 2.80m),

            // Fresh Produce
            ("Iceberg Lettuce", "Fresh Produce", "kg", 30m, 10m, 2.20m),
            ("Tomatoes", "Fresh Produce", "kg", 20m, 8m, 2.50m),
            ("Onions", "Fresh Produce", "kg", 20m, 8m, 1.60m),
            ("Sliced Pickles", "Fresh Produce", "kg", 15m, 5m, 3.00m),
            ("Mushrooms", "Fresh Produce", "kg", 10m, 4m, 4.20m),
            ("Coleslaw Mix", "Fresh Produce", "kg", 20m, 8m, 2.40m),

            // Dry Goods & Sauces
            ("Mashed Potato & Gravy Mix", "Dry Goods", "kg", 15m, 5m, 3.80m),
            ("House Burger Sauce", "Sauces", "kg", 15m, 5m, 3.50m),
            ("Garlic Mayo", "Sauces", "kg", 15m, 5m, 3.60m),
            ("BBQ Sauce", "Sauces", "kg", 15m, 5m, 3.20m),
            ("Spicy Chili Sauce", "Sauces", "kg", 15m, 5m, 3.40m),
            ("Honey Mustard", "Sauces", "kg", 10m, 4m, 3.60m),

            // Beverages
            ("Cola", "Beverages", "cans", 240m, 80m, 0.45m),
            ("Lemon-Lime Soda", "Beverages", "cans", 240m, 80m, 0.45m),
            ("Iced Lemon Tea", "Beverages", "liters", 30m, 10m, 1.20m),
            ("Iced Milk Coffee", "Beverages", "liters", 30m, 10m, 1.80m),
            ("Bottled Water", "Beverages", "pcs", 240m, 100m, 0.25m),

            // Packaging
            ("Burger Wrapper", "Packaging", "pcs", 600m, 200m, 0.04m),
            ("Chicken Box / Bucket", "Packaging", "pcs", 400m, 150m, 0.18m),
            ("Fry Carton", "Packaging", "pcs", 600m, 200m, 0.06m),
            ("Cold Cup & Lid", "Packaging", "pcs", 500m, 150m, 0.08m)
        };

        var existingInv = await context.InventoryItems.ToListAsync();
        var invMap = existingInv.ToDictionary(i => i.Name, i => i, StringComparer.OrdinalIgnoreCase);

        foreach (var (name, cat, unit, stock, par, cost) in inventorySeeds)
        {
            if (!invMap.ContainsKey(name))
            {
                var item = new InventoryItem
                {
                    Name = name,
                    Category = cat,
                    Unit = unit,
                    CurrentStock = stock,
                    ParLevel = par,
                    UnitCost = cost,
                    LastUpdated = DateTime.Now
                };
                context.InventoryItems.Add(item);
                invMap[name] = item;
            }
        }

        await context.SaveChangesAsync();

        // Seed IngredientCategories idempotently from InventoryItems
        var existingIngCatNames = (await context.IngredientCategories
            .Select(c => c.Name)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var catName in invMap.Values.Select(i => i.Category).Distinct())
        {
            if (!existingIngCatNames.Contains(catName))
            {
                context.IngredientCategories.Add(new IngredientCategory { Name = catName });
                existingIngCatNames.Add(catName);
            }
        }
        await context.SaveChangesAsync();

        // Seed IngredientUnits idempotently
        var defaultUnits = new[] { "pcs", "kg", "g", "liters", "ml", "slices", "cans", "packs", "bottles" };
        var existingUnitNames = (await context.IngredientUnits
            .Select(u => u.Name)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var unitName in defaultUnits.Union(invMap.Values.Select(i => i.Unit)))
        {
            if (!existingUnitNames.Contains(unitName))
            {
                context.IngredientUnits.Add(new IngredientUnit { Name = unitName });
                existingUnitNames.Add(unitName);
            }
        }
        await context.SaveChangesAsync();

        // Seed TableZones idempotently from DiningTables
        var existingZoneNames = (await context.TableZones
            .Select(z => z.Name)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var tableZones = await context.DiningTables
            .Select(t => t.Zone)
            .Distinct()
            .ToListAsync();

        foreach (var zoneName in tableZones)
        {
            if (!existingZoneNames.Contains(zoneName))
            {
                context.TableZones.Add(new TableZone { Name = zoneName });
                existingZoneNames.Add(zoneName);
            }
        }
        await context.SaveChangesAsync();

        // 3. Seed MenuItemIngredients (only if none exist yet, or add missing pairs idempotently)
        if (await context.MenuItemIngredients.AnyAsync())
            return;

        var menuMap = (await context.MenuItems.ToListAsync())
            .ToDictionary(m => m.Name, m => m, StringComparer.OrdinalIgnoreCase);

        var recipeDefs = new Dictionary<string, (string Ingredient, decimal Qty)[]>
        {
            ["Classic Cheeseburger"] = new[]
            {
                ("Sesame Burger Bun", 1m), ("Beef Patty", 1m), ("Cheddar Cheese Slice", 1m),
                ("Iceberg Lettuce", 0.03m), ("Tomatoes", 0.03m), ("Sliced Pickles", 0.02m),
                ("House Burger Sauce", 0.02m), ("Burger Wrapper", 1m)
            },
            ["Double Bacon Burger"] = new[]
            {
                ("Brioche Bun", 1m), ("Beef Patty", 2m), ("Bacon Strips", 0.15m),
                ("Cheddar Cheese Slice", 2m), ("BBQ Sauce", 0.02m), ("Burger Wrapper", 1m)
            },
            ["Spicy Crispy Chicken Burger"] = new[]
            {
                ("Sesame Burger Bun", 1m), ("Crispy Chicken Fillet", 1m),
                ("Iceberg Lettuce", 0.03m), ("Garlic Mayo", 0.02m), ("Sliced Pickles", 0.02m), ("Burger Wrapper", 1m)
            },
            ["BBQ Beef Burger"] = new[]
            {
                ("Brioche Bun", 1m), ("Beef Patty", 1m), ("Cheddar Cheese Slice", 1m),
                ("Onion Rings", 0.05m), ("BBQ Sauce", 0.03m), ("Burger Wrapper", 1m)
            },
            ["Mushroom Swiss Burger"] = new[]
            {
                ("Brioche Bun", 1m), ("Beef Patty", 1m), ("Swiss Cheese Slice", 1m),
                ("Mushrooms", 0.05m), ("House Burger Sauce", 0.02m), ("Burger Wrapper", 1m)
            },
            ["Original Crispy Chicken (2 pcs)"] = new[] { ("Crispy Chicken Piece", 2m), ("Chicken Box / Bucket", 1m) },
            ["Original Crispy Chicken (3 pcs)"] = new[] { ("Crispy Chicken Piece", 3m), ("Chicken Box / Bucket", 1m) },
            ["Spicy Wings (6 pcs)"] = new[] { ("Chicken Wings", 0.35m), ("Spicy Chili Sauce", 0.03m), ("Chicken Box / Bucket", 1m) },
            ["Spicy Wings (12 pcs)"] = new[] { ("Chicken Wings", 0.70m), ("Spicy Chili Sauce", 0.06m), ("Chicken Box / Bucket", 1m) },
            ["Chicken Tenders (4 pcs)"] = new[] { ("Chicken Tenders", 0.25m), ("Chicken Box / Bucket", 1m) },
            ["Popcorn Chicken"] = new[] { ("Chicken Tenders", 0.20m), ("Fry Carton", 1m) },

            ["Single Burger Combo"] = new[]
            {
                ("Sesame Burger Bun", 1m), ("Beef Patty", 1m), ("Cheddar Cheese Slice", 1m),
                ("Iceberg Lettuce", 0.03m), ("Tomatoes", 0.03m), ("Sliced Pickles", 0.02m),
                ("House Burger Sauce", 0.02m), ("Burger Wrapper", 1m),
                ("French Fries", 0.15m), ("Fry Carton", 1m), ("Cola", 1m)
            },
            ["Crispy Chicken Box"] = new[]
            {
                ("Crispy Chicken Piece", 2m), ("French Fries", 0.15m), ("Coleslaw Mix", 0.10m),
                ("Chicken Box / Bucket", 1m), ("Fry Carton", 1m), ("Cola", 1m)
            },
            ["Family Feast Bucket"] = new[]
            {
                ("Crispy Chicken Piece", 8m), ("French Fries", 0.60m),
                ("Chicken Box / Bucket", 1m), ("Fry Carton", 2m), ("Cola", 4m)
            },

            ["French Fries (Regular)"] = new[] { ("French Fries", 0.15m), ("Fry Carton", 1m) },
            ["French Fries (Large)"] = new[] { ("French Fries", 0.30m), ("Fry Carton", 1m) },
            ["Cheese Fries"] = new[] { ("French Fries", 0.20m), ("Cheese Sauce", 0.06m), ("Fry Carton", 1m) },
            ["Onion Rings"] = new[] { ("Onion Rings", 0.18m), ("Fry Carton", 1m) },
            ["Mozzarella Sticks (5 pcs)"] = new[] { ("Mozzarella Sticks", 5m), ("Fry Carton", 1m) },
            ["Mashed Potatoes with Gravy"] = new[] { ("Mashed Potato & Gravy Mix", 0.12m), ("Cold Cup & Lid", 1m) },
            ["Coleslaw"] = new[] { ("Coleslaw Mix", 0.12m), ("Cold Cup & Lid", 1m) },

            ["Cola"] = new[] { ("Cola", 1m) },
            ["Lemon-Lime Soda"] = new[] { ("Lemon-Lime Soda", 1m) },
            ["Iced Lemon Tea"] = new[] { ("Iced Lemon Tea", 0.35m), ("Cold Cup & Lid", 1m) },
            ["Iced Milk Coffee"] = new[] { ("Iced Milk Coffee", 0.30m), ("Cold Cup & Lid", 1m) },
            ["Bottled Water"] = new[] { ("Bottled Water", 1m) },
            ["Strawberry Milkshake"] = new[] { ("Soft Serve Ice Cream Mix", 0.25m), ("Cold Cup & Lid", 1m) },
            ["Chocolate Milkshake"] = new[] { ("Soft Serve Ice Cream Mix", 0.25m), ("Cold Cup & Lid", 1m) },

            ["Soft Serve Ice Cream Cone"] = new[] { ("Soft Serve Ice Cream Mix", 0.12m) },
            ["Chocolate Sundae"] = new[] { ("Soft Serve Ice Cream Mix", 0.15m), ("Cold Cup & Lid", 1m) },
            ["Apple Pie"] = new[] { ("Apple Pie", 1m) },
            ["Brownie Bite"] = new[] { ("Brownie Bite", 1m) },

            ["Garlic Mayo"] = new[] { ("Garlic Mayo", 0.04m) },
            ["Spicy Chili Sauce"] = new[] { ("Spicy Chili Sauce", 0.04m) },
            ["BBQ Sauce"] = new[] { ("BBQ Sauce", 0.04m) },
            ["Honey Mustard"] = new[] { ("Honey Mustard", 0.04m) },
            ["Extra Cheese Slice"] = new[] { ("Cheddar Cheese Slice", 1m) }
        };

        foreach (var (menuName, ingredients) in recipeDefs)
        {
            if (!menuMap.TryGetValue(menuName, out var menuItem))
                continue;

            foreach (var (ingName, qty) in ingredients)
            {
                if (!invMap.TryGetValue(ingName, out var invItem))
                    continue;

                context.MenuItemIngredients.Add(new MenuItemIngredient
                {
                    MenuItemId = menuItem.Id,
                    InventoryItemId = invItem.Id,
                    QuantityRequired = qty
                });
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedUsersAndRolesAsync(ApplicationDbContext context)
    {
        if (!await context.AppRoles.AnyAsync())
        {
            var adminRole = new AppRole
            {
                Name = "Admin",
                Description = "Full access to all system modules, settings, and users.",
                IsSystem = true,
                Permissions = PermissionCatalog.All
                    .Select(p => new RolePermission { PermissionKey = p.Key })
                    .ToList()
            };

            var managerRole = new AppRole
            {
                Name = "Manager",
                Description = "Manage POS, orders, kitchen, tables, menu, inventory, and reports.",
                IsSystem = false,
                Permissions = new[] { "Dashboard", "POS", "Orders", "Kitchen", "Tables", "Menu", "Inventory", "Reports" }
                    .Select(k => new RolePermission { PermissionKey = k })
                    .ToList()
            };

            var cashierRole = new AppRole
            {
                Name = "Cashier",
                Description = "Operate POS terminal, manage orders, and view table status.",
                IsSystem = false,
                Permissions = new[] { "Dashboard", "POS", "Orders", "Tables" }
                    .Select(k => new RolePermission { PermissionKey = k })
                    .ToList()
            };

            var kitchenRole = new AppRole
            {
                Name = "Kitchen",
                Description = "Access Food Kitchen and Drink Prep queues.",
                IsSystem = false,
                Permissions = new[] { "Kitchen" }
                    .Select(k => new RolePermission { PermissionKey = k })
                    .ToList()
            };

            context.AppRoles.AddRange(adminRole, managerRole, cashierRole, kitchenRole);
            await context.SaveChangesAsync();
        }
        else
        {
            var existingAdmin = await context.AppRoles
                .Include(r => r.Permissions)
                .FirstOrDefaultAsync(r => r.IsSystem || r.Name == "Admin");
            if (existingAdmin != null)
            {
                var existingKeys = existingAdmin.Permissions
                    .Select(p => p.PermissionKey)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                foreach (var perm in PermissionCatalog.All)
                {
                    if (!existingKeys.Contains(perm.Key))
                    {
                        context.RolePermissions.Add(new RolePermission
                        {
                            RoleId = existingAdmin.Id,
                            PermissionKey = perm.Key
                        });
                    }
                }
                await context.SaveChangesAsync();
            }
        }

        if (!await context.AppUsers.AnyAsync())
        {
            var roles = await context.AppRoles.ToDictionaryAsync(r => r.Name, StringComparer.OrdinalIgnoreCase);
            if (roles.TryGetValue("Admin", out var admin))
            {
                context.AppUsers.Add(new AppUser
                {
                    Username = "admin",
                    FullName = "System Administrator",
                    PasswordHash = RestaurantManagement.Services.PasswordHelper.HashPassword("admin123"),
                    RoleId = admin.Id,
                    IsActive = true
                });
            }
            if (roles.TryGetValue("Cashier", out var cashier))
            {
                context.AppUsers.Add(new AppUser
                {
                    Username = "cashier",
                    FullName = "POS Cashier",
                    PasswordHash = RestaurantManagement.Services.PasswordHelper.HashPassword("cashier123"),
                    RoleId = cashier.Id,
                    IsActive = true
                });
            }
            if (roles.TryGetValue("Kitchen", out var kitchen))
            {
                context.AppUsers.Add(new AppUser
                {
                    Username = "kitchen",
                    FullName = "Kitchen Staff",
                    PasswordHash = RestaurantManagement.Services.PasswordHelper.HashPassword("kitchen123"),
                    RoleId = kitchen.Id,
                    IsActive = true
                });
            }
            await context.SaveChangesAsync();
        }
    }
}
