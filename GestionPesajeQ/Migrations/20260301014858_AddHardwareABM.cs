using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionPesajeQ.Migrations
{
    public partial class AddHardwareABM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Balanzas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaudRate = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Balanzas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PuestosPC",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BalanzaId = table.Column<int>(type: "int", nullable: true),
                    IssuancePointId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PuestosPC", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PuestosPC_Balanzas_BalanzaId",
                        column: x => x.BalanzaId,
                        principalTable: "Balanzas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PuestosPC_IssuancePoints_IssuancePointId",
                        column: x => x.IssuancePointId,
                        principalTable: "IssuancePoints",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PuestosPC_BalanzaId",
                table: "PuestosPC",
                column: "BalanzaId");

            migrationBuilder.CreateIndex(
                name: "IX_PuestosPC_IssuancePointId",
                table: "PuestosPC",
                column: "IssuancePointId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "PuestosPC");
            migrationBuilder.DropTable(name: "Balanzas");
        }
    }
}
