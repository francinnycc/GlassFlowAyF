using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GlassFlowAyF.Migrations
{
    /// <inheritdoc />
    public partial class Modulo21RealidadAumentada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Modelo3DUrl",
                table: "PropuestasVisuales",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Modelo3DUrl",
                table: "Productos",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SesionesRA",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SolicitudCotizacionId = table.Column<int>(type: "int", nullable: false),
                    PropuestaVisualId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InicioUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UltimaActividadUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    FinUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Variante = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SesionesRA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SesionesRA_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SesionesRA_PropuestasVisuales_PropuestaVisualId",
                        column: x => x.PropuestaVisualId,
                        principalTable: "PropuestasVisuales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SesionesRA_SolicitudesCotizacion_SolicitudCotizacionId",
                        column: x => x.SolicitudCotizacionId,
                        principalTable: "SolicitudesCotizacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Modelo3DUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                column: "Modelo3DUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3,
                column: "Modelo3DUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4,
                column: "Modelo3DUrl",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRA_Estado_UltimaActividadUtc",
                table: "SesionesRA",
                columns: new[] { "Estado", "UltimaActividadUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRA_InicioUtc",
                table: "SesionesRA",
                column: "InicioUtc");

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRA_PropuestaVisualId",
                table: "SesionesRA",
                column: "PropuestaVisualId");

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRA_SolicitudCotizacionId",
                table: "SesionesRA",
                column: "SolicitudCotizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRA_UsuarioId",
                table: "SesionesRA",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SesionesRA");

            migrationBuilder.DropColumn(
                name: "Modelo3DUrl",
                table: "PropuestasVisuales");

            migrationBuilder.DropColumn(
                name: "Modelo3DUrl",
                table: "Productos");
        }
    }
}
