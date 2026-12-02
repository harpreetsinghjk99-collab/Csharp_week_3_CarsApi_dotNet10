using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarsApi.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationAndCost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "InternalCostPrice",
                table: "Cars",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationNumber",
                table: "Cars",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "InternalCostPrice", "RegistrationNumber" },
                values: new object[] { 17500m, "AB22 XYZ" });

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "InternalCostPrice", "RegistrationNumber" },
                values: new object[] { 12000m, "CD20 MNO" });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "FuelType", "InternalCostPrice", "Make", "Model", "Price", "RegistrationNumber", "Year" },
                values: new object[,]
                {
                    { 3, 3, 31000m, "Tesla", "Model 3", 38990m, "EF23 PQR", 2023 },
                    { 4, 2, 14200m, "Volkswagen", "Golf", 18200m, "GH21 STU", 2021 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "InternalCostPrice",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "RegistrationNumber",
                table: "Cars");
        }
    }
}
