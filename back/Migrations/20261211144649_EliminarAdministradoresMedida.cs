using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class EliminarAdministradoresMedida : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedidasAdministradores");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MedidasAdministradores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DespachoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedidaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedidasAdministradores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedidasAdministradores_Despachos_DespachoId",
                        column: x => x.DespachoId,
                        principalTable: "Despachos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedidasAdministradores_MedidasDescongestion_MedidaId",
                        column: x => x.MedidaId,
                        principalTable: "MedidasDescongestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedidasAdministradores_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedidasAdministradores_DespachoId",
                table: "MedidasAdministradores",
                column: "DespachoId");

            migrationBuilder.CreateIndex(
                name: "IX_MedidasAdministradores_UsuarioId",
                table: "MedidasAdministradores",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "UX_MedidasAdministradores_Despacho",
                table: "MedidasAdministradores",
                columns: new[] { "MedidaId", "DespachoId" },
                unique: true);
        }
    }
}
