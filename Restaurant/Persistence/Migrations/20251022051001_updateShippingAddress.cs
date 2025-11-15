using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class updateShippingAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_Street",
                table: "Orders",
                newName: "Street");

            migrationBuilder.RenameColumn(
                name: "Address_RecipientName",
                table: "Orders",
                newName: "RecipientName");

            migrationBuilder.RenameColumn(
                name: "Address_PhoneNumber",
                table: "Orders",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Address_Country",
                table: "Orders",
                newName: "Country");

            migrationBuilder.RenameColumn(
                name: "Address_City",
                table: "Orders",
                newName: "City");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Street",
                table: "Orders",
                newName: "Address_Street");

            migrationBuilder.RenameColumn(
                name: "RecipientName",
                table: "Orders",
                newName: "Address_RecipientName");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Orders",
                newName: "Address_PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Country",
                table: "Orders",
                newName: "Address_Country");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Orders",
                newName: "Address_City");
        }
    }
}
