using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrencyRateResetAndMultiPromo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TargetCategoryIds",
                table: "PromotionRules",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetMenuItemIds",
                table: "PromotionRules",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExchangeRate",
                table: "AppSettings",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderNumberResetAt",
                table: "AppSettings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AppSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ExchangeRate", "OrderNumberResetAt" },
                values: new object[] { 1.0000m, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TargetCategoryIds",
                table: "PromotionRules");

            migrationBuilder.DropColumn(
                name: "TargetMenuItemIds",
                table: "PromotionRules");

            migrationBuilder.DropColumn(
                name: "ExchangeRate",
                table: "AppSettings");

            migrationBuilder.DropColumn(
                name: "OrderNumberResetAt",
                table: "AppSettings");
        }
    }
}
