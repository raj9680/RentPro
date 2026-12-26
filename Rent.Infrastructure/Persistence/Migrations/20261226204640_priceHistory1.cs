using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rent.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class priceHistory1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceHistory_RentalPriceHistory_PriceHistoryId",
                table: "InvoiceHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_RentalPriceHistory_Users_RenterId",
                table: "RentalPriceHistory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RentalPriceHistory",
                table: "RentalPriceHistory");

            migrationBuilder.RenameTable(
                name: "RentalPriceHistory",
                newName: "PriceHistory");

            migrationBuilder.RenameIndex(
                name: "IX_RentalPriceHistory_RenterId",
                table: "PriceHistory",
                newName: "IX_PriceHistory_RenterId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PriceHistory",
                table: "PriceHistory",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceHistory_PriceHistory_PriceHistoryId",
                table: "InvoiceHistory",
                column: "PriceHistoryId",
                principalTable: "PriceHistory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PriceHistory_Users_RenterId",
                table: "PriceHistory",
                column: "RenterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceHistory_PriceHistory_PriceHistoryId",
                table: "InvoiceHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_PriceHistory_Users_RenterId",
                table: "PriceHistory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PriceHistory",
                table: "PriceHistory");

            migrationBuilder.RenameTable(
                name: "PriceHistory",
                newName: "RentalPriceHistory");

            migrationBuilder.RenameIndex(
                name: "IX_PriceHistory_RenterId",
                table: "RentalPriceHistory",
                newName: "IX_RentalPriceHistory_RenterId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RentalPriceHistory",
                table: "RentalPriceHistory",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceHistory_RentalPriceHistory_PriceHistoryId",
                table: "InvoiceHistory",
                column: "PriceHistoryId",
                principalTable: "RentalPriceHistory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalPriceHistory_Users_RenterId",
                table: "RentalPriceHistory",
                column: "RenterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
