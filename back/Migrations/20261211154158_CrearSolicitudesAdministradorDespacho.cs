using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearSolicitudesAdministradorDespacho : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SolicitudesAdministradorDespacho",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DespachoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsejoSeccionalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SolicitanteUsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdministradorActualUsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NuevoPrimerNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NuevoSegundoNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NuevoPrimerApellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NuevoSegundoApellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NuevoCorreoElectronico = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    CorreoEnviado = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacionUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolicitudesAdministradorDespacho", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SolicitudesAdministradorDespacho_Despachos_DespachoId",
                        column: x => x.DespachoId,
                        principalTable: "Despachos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesAdministradorDespacho_MaestraConsejosSeccionales_ConsejoSeccionalId",
                        column: x => x.ConsejoSeccionalId,
                        principalTable: "MaestraConsejosSeccionales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesAdministradorDespacho_Usuarios_AdministradorActualUsuarioId",
                        column: x => x.AdministradorActualUsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitudesAdministradorDespacho_Usuarios_SolicitanteUsuarioId",
                        column: x => x.SolicitanteUsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAdministradorDespacho_AdministradorActualUsuarioId",
                table: "SolicitudesAdministradorDespacho",
                column: "AdministradorActualUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAdministradorDespacho_ConsejoSeccionalId",
                table: "SolicitudesAdministradorDespacho",
                column: "ConsejoSeccionalId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAdministradorDespacho_DespachoId",
                table: "SolicitudesAdministradorDespacho",
                column: "DespachoId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAdministradorDespacho_FechaCreacionUtc",
                table: "SolicitudesAdministradorDespacho",
                column: "FechaCreacionUtc");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesAdministradorDespacho_SolicitanteUsuarioId",
                table: "SolicitudesAdministradorDespacho",
                column: "SolicitanteUsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SolicitudesAdministradorDespacho");
        }
    }
}
