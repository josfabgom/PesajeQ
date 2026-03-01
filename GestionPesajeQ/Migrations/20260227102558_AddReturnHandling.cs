using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionPesajeQ.Migrations
{
    /// <inheritdoc />
    public partial class AddReturnHandling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReturned",
                table: "ShipmentItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReturnedAt",
                table: "ShipmentItems",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReturned",
                table: "ShipmentItems");

            migrationBuilder.DropColumn(
                name: "ReturnedAt",
                table: "ShipmentItems");
        }
    }
}
