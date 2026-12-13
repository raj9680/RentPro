using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rent.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class bed_c : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RenterId",
                table: "Beds",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Beds_RenterId",
                table: "Beds",
                column: "RenterId",
                unique: true,
                filter: "[RenterId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Beds_Users_RenterId",
                table: "Beds",
                column: "RenterId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Beds_Users_RenterId",
                table: "Beds");

            migrationBuilder.DropIndex(
                name: "IX_Beds_RenterId",
                table: "Beds");

            migrationBuilder.DropColumn(
                name: "RenterId",
                table: "Beds");
        }
    }
}
