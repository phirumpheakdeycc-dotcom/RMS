using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddTablesAndPosFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiningTableId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "Orders",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountPercent",
                table: "Orders",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Subtotal",
                table: "Orders",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAmount",
                table: "Orders",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "DiningTables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Seats = table.Column<int>(type: "int", nullable: false),
                    Zone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ActiveOrderId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiningTables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiningTables_Orders_ActiveOrderId",
                        column: x => x.ActiveOrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "DiningTables",
                columns: new[] { "Id", "ActiveOrderId", "Seats", "Status", "TableNumber", "Zone" },
                values: new object[,]
                {
                    { 1, null, 2, 0, "T-01", "Window" },
                    { 2, null, 2, 0, "T-02", "Window" },
                    { 3, null, 4, 0, "T-03", "Main Hall" },
                    { 4, 1, 4, 1, "T-04", "Main Hall" },
                    { 5, 7, 4, 1, "T-05", "Main Hall" },
                    { 6, null, 6, 0, "T-06", "Main Hall" },
                    { 7, null, 6, 0, "T-07", "Main Hall" },
                    { 8, null, 2, 2, "T-08", "Patio" },
                    { 9, null, 4, 0, "T-09", "Patio" },
                    { 10, null, 6, 0, "T-10", "Patio" }
                });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DiningTableId", "DiscountAmount", "DiscountPercent", "Subtotal", "TableOrRider", "TaxAmount", "TotalAmount" },
                values: new object[] { 4, 0m, 0m, 47.90m, "T-04", 4.79m, 52.69m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DiningTableId", "DiscountAmount", "DiscountPercent", "Subtotal", "TaxAmount", "TotalAmount" },
                values: new object[] { null, 0m, 0m, 32.00m, 3.20m, 35.20m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DiningTableId", "DiscountAmount", "DiscountPercent", "Subtotal", "TaxAmount", "TotalAmount" },
                values: new object[] { null, 0m, 0m, 22.45m, 2.25m, 24.70m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DiningTableId", "DiscountAmount", "DiscountPercent", "Subtotal", "TableOrRider", "TaxAmount", "TotalAmount" },
                values: new object[] { 9, 0m, 0m, 57.90m, "T-09", 5.79m, 63.69m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DiningTableId", "DiscountAmount", "DiscountPercent", "Subtotal", "TableOrRider", "TaxAmount", "TotalAmount" },
                values: new object[] { 2, 0m, 0m, 28.50m, "T-02", 2.85m, 31.35m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "DiningTableId", "DiscountAmount", "DiscountPercent", "Subtotal", "TaxAmount", "TotalAmount" },
                values: new object[] { null, 0m, 0m, 16.95m, 1.70m, 18.65m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "DiningTableId", "DiscountAmount", "DiscountPercent", "Subtotal", "TableOrRider", "TaxAmount", "TotalAmount" },
                values: new object[] { 5, 0m, 0m, 38.40m, "T-05", 3.84m, 42.24m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "DiningTableId", "DiscountAmount", "DiscountPercent", "Subtotal", "TaxAmount", "TotalAmount" },
                values: new object[] { null, 0m, 0m, 25.20m, 2.52m, 27.72m });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DiningTableId",
                table: "Orders",
                column: "DiningTableId");

            migrationBuilder.CreateIndex(
                name: "IX_DiningTables_ActiveOrderId",
                table: "DiningTables",
                column: "ActiveOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_DiningTables_DiningTableId",
                table: "Orders",
                column: "DiningTableId",
                principalTable: "DiningTables",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_DiningTables_DiningTableId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "DiningTables");

            migrationBuilder.DropIndex(
                name: "IX_Orders_DiningTableId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DiningTableId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DiscountPercent",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Subtotal",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "TableOrRider", "TotalAmount" },
                values: new object[] { "Table 04", 47.90m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "TotalAmount",
                value: 32.00m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "TotalAmount",
                value: 22.45m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "TableOrRider", "TotalAmount" },
                values: new object[] { "Table 09", 57.90m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "TableOrRider", "TotalAmount" },
                values: new object[] { "Table 02", 28.50m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "TotalAmount",
                value: 16.95m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "TableOrRider", "TotalAmount" },
                values: new object[] { "Table 05", 38.40m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "TotalAmount",
                value: 25.20m);
        }
    }
}
