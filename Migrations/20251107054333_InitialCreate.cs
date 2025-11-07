using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ejercicio2IA.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "proceso",
                columns: table => new
                {
                    id_proceso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proceso", x => x.id_proceso);
                });

            migrationBuilder.CreateTable(
                name: "subproceso",
                columns: table => new
                {
                    id_subproceso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_proceso = table.Column<int>(type: "int", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subproceso", x => x.id_subproceso);
                    table.ForeignKey(
                        name: "FK_subproceso_proceso_id_proceso",
                        column: x => x.id_proceso,
                        principalTable: "proceso",
                        principalColumn: "id_proceso",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "caso_uso",
                columns: table => new
                {
                    id_caso_uso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_subproceso = table.Column<int>(type: "int", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    actor_principal = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    tipo_caso_uso = table.Column<short>(type: "smallint", nullable: true),
                    precondiciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    postcondiciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    criterios_de_aceptacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_caso_uso", x => x.id_caso_uso);
                    table.ForeignKey(
                        name: "FK_caso_uso_subproceso_id_subproceso",
                        column: x => x.id_subproceso,
                        principalTable: "subproceso",
                        principalColumn: "id_subproceso",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_caso_uso_id_subproceso",
                table: "caso_uso",
                column: "id_subproceso");

            migrationBuilder.CreateIndex(
                name: "IX_subproceso_id_proceso",
                table: "subproceso",
                column: "id_proceso");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "caso_uso");

            migrationBuilder.DropTable(
                name: "subproceso");

            migrationBuilder.DropTable(
                name: "proceso");
        }
    }
}
