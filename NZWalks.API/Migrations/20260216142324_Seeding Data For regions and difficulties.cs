using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingDataForregionsanddifficulties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("055eae0a-2797-4ebf-b6ec-53ed8c19be50"), "Easy" },
                    { new Guid("1aa88843-2157-4025-8047-9a48151deef7"), "Medium" },
                    { new Guid("1b1a7b3f-d2fc-40f8-b0c7-a0d8d5347fe0"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("002124ab-29a2-42c2-9f1d-7eb0bd609ee7"), "AKL", "Auckland", "AKL.jpg" },
                    { new Guid("030eae1d-82f4-4b96-8978-4783db684724"), "BOP", "Bay of planty", "BOP.jpg" },
                    { new Guid("61138283-704a-4e29-9804-c6ac3ad28d0c"), "NSN", "Nelson", "NSN.jpg" },
                    { new Guid("966a9eed-582f-448d-be1f-e336a8105655"), "STL", "SouthLand", "STL.jpg" },
                    { new Guid("a90cde2f-e45b-4f99-ae3f-0f1de8cf3c4a"), "WGN", "Wellington", "WGN.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("055eae0a-2797-4ebf-b6ec-53ed8c19be50"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("1aa88843-2157-4025-8047-9a48151deef7"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("1b1a7b3f-d2fc-40f8-b0c7-a0d8d5347fe0"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("002124ab-29a2-42c2-9f1d-7eb0bd609ee7"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("030eae1d-82f4-4b96-8978-4783db684724"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("61138283-704a-4e29-9804-c6ac3ad28d0c"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("966a9eed-582f-448d-be1f-e336a8105655"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("a90cde2f-e45b-4f99-ae3f-0f1de8cf3c4a"));
        }
    }
}
