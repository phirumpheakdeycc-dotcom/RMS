using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddSettingsAndPromotions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Language = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ThemeMode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AccentColor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UiDensity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ShowDishImages = table.Column<bool>(type: "bit", nullable: false),
                    RestaurantName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    TaxRatePercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    ServiceChargePercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    CurrencySymbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    OrderNumberResetTime = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    RoundingMode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PromotionRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    RuleType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TargetType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TargetCategoryId = table.Column<int>(type: "int", nullable: true),
                    TargetMenuItemId = table.Column<int>(type: "int", nullable: true),
                    DiscountValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    BuyQuantity = table.Column<int>(type: "int", nullable: false),
                    FreeQuantity = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionRules_Categories_TargetCategoryId",
                        column: x => x.TargetCategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PromotionRules_MenuItems_TargetMenuItemId",
                        column: x => x.TargetMenuItemId,
                        principalTable: "MenuItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "AppSettings",
                columns: new[] { "Id", "AccentColor", "CurrencySymbol", "Language", "OrderNumberResetTime", "RestaurantName", "RoundingMode", "ServiceChargePercent", "ShowDishImages", "TaxRatePercent", "ThemeMode", "UiDensity" },
                values: new object[] { 1, "#18181B", "$", "en", "00:00", "BistroPOS", "none", 0.00m, true, 10.00m, "light", "comfortable" });

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRules_TargetCategoryId",
                table: "PromotionRules",
                column: "TargetCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRules_TargetMenuItemId",
                table: "PromotionRules",
                column: "TargetMenuItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettings");

            migrationBuilder.DropTable(
                name: "PromotionRules");
        }
    }
}
