using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionPesajeQ.Migrations
{
    /// <inheritdoc />
    public partial class AddDarkThemeAndProductEnabled : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDarkMode",
                table: "SystemSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDarkMode",
                table: "SystemSettings");
        }
    }
}
