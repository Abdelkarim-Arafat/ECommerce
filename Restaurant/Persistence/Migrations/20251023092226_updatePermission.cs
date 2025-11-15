using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class updatePermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 7, "permissions", "cart:read", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 8, "permissions", "cart:add", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 9, "permissions", "cart:update", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 10, "permissions", "category:read", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 11, "permissions", "category:add", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 12, "permissions", "category:update", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 13, "permissions", "order:read", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 14, "permissions", "order:add", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 15, "permissions", "order:update", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 16, "permissions", "product:read", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 17, "permissions", "product:add", "01993360-1c16-7b36-b67e-2afc0aae6f4d" },
                    { 18, "permissions", "product:update", "01993360-1c16-7b36-b67e-2afc0aae6f4d" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 18);
        }
    }
}
