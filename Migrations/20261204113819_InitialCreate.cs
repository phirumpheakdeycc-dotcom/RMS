using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    OrderType = table.Column<int>(type: "int", nullable: false),
                    TableOrRider = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenuItems_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    MenuItemId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalTable: "MenuItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Light starters, crispy bites, and sharing plates.", "Appetizers" },
                    { 2, "Signature grilled dishes, pastas, and chef specials.", "Main Courses" },
                    { 3, "House-made pastries, cakes, and sweet treats.", "Desserts" },
                    { 4, "Freshly brewed coffees, artisanal teas, and cold drinks.", "Beverages" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CustomerEmail", "CustomerName", "OrderDate", "OrderType", "Priority", "Status", "TableOrRider", "TotalAmount" },
                values: new object[,]
                {
                    { 1, "sophia.chen@example.com", "Sophia Chen", new DateTime(2026, 12, 4, 18, 10, 0, 0, DateTimeKind.Unspecified), 0, 2, 0, "Table 04", 47.90m },
                    { 2, "marcus.v@example.com", "Marcus Vance", new DateTime(2026, 12, 4, 17, 55, 0, 0, DateTimeKind.Unspecified), 2, 2, 1, "Rider #12 (Alex)", 32.00m },
                    { 3, "elena.r@example.com", "Elena Rostova", new DateTime(2026, 12, 4, 17, 40, 0, 0, DateTimeKind.Unspecified), 1, 1, 2, "Self", 22.45m },
                    { 4, "liam.oc@example.com", "Liam O'Connor", new DateTime(2026, 12, 4, 17, 15, 0, 0, DateTimeKind.Unspecified), 0, 1, 3, "Table 09", 57.90m },
                    { 5, "nadia.p@example.com", "Nadia Patel", new DateTime(2026, 12, 4, 16, 45, 0, 0, DateTimeKind.Unspecified), 0, 0, 3, "Table 02", 28.50m },
                    { 6, "daniel.kim@example.com", "Daniel Kim", new DateTime(2026, 12, 4, 16, 20, 0, 0, DateTimeKind.Unspecified), 2, 0, 4, "Rider #07 (Sam)", 16.95m },
                    { 7, "hannah.b@example.com", "Hannah Brooks", new DateTime(2026, 12, 4, 18, 5, 0, 0, DateTimeKind.Unspecified), 0, 2, 1, "Table 05", 38.40m },
                    { 8, "omar.f@example.com", "Omar Farooq", new DateTime(2026, 12, 4, 18, 22, 0, 0, DateTimeKind.Unspecified), 1, 1, 0, "Self", 25.20m }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "IsAvailable", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Lightly breaded squid rings served with garlic aioli and lemon.", null, true, "Crispy Calamari", 9.50m },
                    { 2, 1, "Toasted sourdough topped with heirloom tomato, basil, and balsamic glaze.", null, true, "Bruschetta Trio", 7.75m },
                    { 3, 1, "Hand-cut fries tossed in white truffle oil, parmesan, and parsley.", null, true, "Truffle Parmesan Fries", 6.50m },
                    { 4, 2, "12oz prime ribeye with roasted garlic butter and seasonal vegetables.", null, true, "Grilled Ribeye Steak", 28.90m },
                    { 5, 2, "Atlantic salmon fillet with herb risotto and lemon-caper sauce.", null, true, "Pan-Seared Salmon", 22.50m },
                    { 6, 2, "Double Wagyu patty, aged cheddar, caramelized onions, and brioche bun.", null, true, "Wagyu Smash Burger", 16.95m },
                    { 7, 3, "Espresso-soaked ladyfingers layered with mascarpone cream and cocoa.", null, true, "Classic Tiramisu", 8.25m },
                    { 8, 3, "Warm dark chocolate cake with a molten center and vanilla gelato.", null, true, "Molten Lava Cake", 8.95m },
                    { 9, 4, "Ceremonial-grade matcha whisked with oat milk over crystal ice.", null, true, "Iced Matcha Latte", 5.50m },
                    { 10, 4, "Refreshing Japanese yuzu citrus with sparkling mineral water and mint.", null, true, "Sparkling Yuzu Lemonade", 4.75m }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "MenuItemId", "OrderId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 4, 1, 1, 28.90m },
                    { 2, 1, 1, 2, 9.50m },
                    { 3, 5, 2, 1, 22.50m },
                    { 4, 1, 2, 1, 9.50m },
                    { 5, 6, 3, 1, 16.95m },
                    { 6, 9, 3, 1, 5.50m },
                    { 7, 4, 4, 1, 28.90m },
                    { 8, 5, 4, 1, 22.50m },
                    { 9, 3, 4, 1, 6.50m },
                    { 10, 2, 5, 2, 7.75m },
                    { 11, 7, 5, 1, 8.25m },
                    { 12, 10, 5, 1, 4.75m },
                    { 13, 6, 6, 1, 16.95m },
                    { 14, 4, 7, 1, 28.90m },
                    { 15, 1, 7, 1, 9.50m },
                    { 16, 6, 8, 1, 16.95m },
                    { 17, 7, 8, 1, 8.25m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_CategoryId",
                table: "MenuItems",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_MenuItemId",
                table: "OrderItems",
                column: "MenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
