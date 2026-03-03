using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionPesajeQ.Migrations
{
    /// <inheritdoc />
    public partial class AddZebraPrinterConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrinterSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrinterName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LabelWidth = table.Column<int>(type: "int", nullable: false),
                    LabelHeight = table.Column<int>(type: "int", nullable: false),
                    ZplTemplate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UseZebra = table.Column<bool>(type: "bit", nullable: false),
                    PuestoPCId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrinterSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrinterSettings_PuestosPC_PuestoPCId",
                        column: x => x.PuestoPCId,
                        principalTable: "PuestosPC",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrinterSettings_PuestoPCId",
                table: "PrinterSettings",
                column: "PuestoPCId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrinterSettings");
        }
    }
}
