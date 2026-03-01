using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionPesajeQ.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultBranchToSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DefaultOriginBranchId",
                table: "SystemSettings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSettings_DefaultOriginBranchId",
                table: "SystemSettings",
                column: "DefaultOriginBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSettings_Branches_DefaultOriginBranchId",
                table: "SystemSettings",
                column: "DefaultOriginBranchId",
                principalTable: "Branches",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemSettings_Branches_DefaultOriginBranchId",
                table: "SystemSettings");

            migrationBuilder.DropIndex(
                name: "IX_SystemSettings_DefaultOriginBranchId",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "DefaultOriginBranchId",
                table: "SystemSettings");
        }
    }
}
