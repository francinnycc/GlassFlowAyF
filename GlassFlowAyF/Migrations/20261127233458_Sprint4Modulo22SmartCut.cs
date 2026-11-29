using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GlassFlowAyF.Migrations
{
    /// <inheritdoc />
    public partial class Sprint4Modulo22SmartCut : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OptimizacionesMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrdenProduccionId = table.Column<int>(type: "int", nullable: false),
                    MaterialId = table.Column<int>(type: "int", nullable: false),
                    AnchoLamina = table.Column<int>(type: "int", nullable: false),
                    AltoLamina = table.Column<int>(type: "int", nullable: false),
                    AnchoPieza = table.Column<int>(type: "int", nullable: false),
                    AltoPieza = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Separacion = table.Column<int>(type: "int", nullable: false),
                    PermitirGiro = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CostoLamina = table.Column<decimal>(type: "decimal(14,2)", nullable: false),
                    Laminas = table.Column<int>(type: "int", nullable: false),
                    Capacidad = table.Column<int>(type: "int", nullable: false),
                    Girado = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FechaUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UsuarioId = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptimizacionesMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OptimizacionesMaterial_Materiales_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materiales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OptimizacionesMaterial_OrdenesProduccion_OrdenProduccionId",
                        column: x => x.OrdenProduccionId,
                        principalTable: "OrdenesProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_OptimizacionesMaterial_MaterialId",
                table: "OptimizacionesMaterial",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_OptimizacionesMaterial_OrdenProduccionId",
                table: "OptimizacionesMaterial",
                column: "OrdenProduccionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OptimizacionesMaterial");
        }
    }
}
