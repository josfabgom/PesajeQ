using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionPesajeQ.Migrations
{
    /// <inheritdoc />
    public partial class AddOriginToShipment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Branches_DestinationBranchId",
                table: "Shipments");

            migrationBuilder.AddColumn<int>(
                name: "OriginBranchId",
                table: "Shipments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_OriginBranchId",
                table: "Shipments",
                column: "OriginBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Branches_DestinationBranchId",
                table: "Shipments",
                column: "DestinationBranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Branches_OriginBranchId",
                table: "Shipments",
                column: "OriginBranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Branches_DestinationBranchId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Branches_OriginBranchId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_OriginBranchId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "OriginBranchId",
                table: "Shipments");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Branches_DestinationBranchId",
                table: "Shipments",
                column: "DestinationBranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
