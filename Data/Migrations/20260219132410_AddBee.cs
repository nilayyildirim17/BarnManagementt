using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AnimalTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProductionIntervalInMinutes",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AnimalTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProductionIntervalInMinutes",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AnimalTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProductionIntervalInMinutes",
                value: 3);

            migrationBuilder.InsertData(
                table: "AnimalTypes",
                columns: new[] { "Id", "LifetimeInYears", "Name", "Price", "ProductName", "ProductSalePrice", "ProductionIntervalInMinutes" },
                values: new object[] { 4, 2, "Arı", 100m, "Bal", 40m, 4 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "AnimalTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProductionIntervalInMinutes",
                value: 60);

            migrationBuilder.UpdateData(
                table: "AnimalTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProductionIntervalInMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "AnimalTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProductionIntervalInMinutes",
                value: 120);
        }
    }
}
