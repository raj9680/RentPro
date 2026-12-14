using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rent.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RPH_c1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Beds_Users_RenterId",
                table: "Beds");

            migrationBuilder.DropIndex(
                name: "IX_Beds_RenterId",
                table: "Beds");

            migrationBuilder.DropColumn(
                name: "RentedOn",
                table: "Beds");

            migrationBuilder.DropColumn(
                name: "RenterId",
                table: "Beds");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RentedOn",
                table: "Beds",
                type: "datetime2",
                nullable: true);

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
    }
}
