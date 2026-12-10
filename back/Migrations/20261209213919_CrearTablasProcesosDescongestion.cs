using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablasProcesosDescongestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProcesosDescongestion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedidaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DistribucionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(23)", maxLength: 23, nullable: false),
                    EstadoProceso = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaUltimaActuacion = table.Column<DateOnly>(type: "date", nullable: false),
                    LinkProceso = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    EstadoEnvio = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaEnvioUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnviadoPorUsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NotaEnvio = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacionUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcesosDescongestion", x => x.Id);
                    table.CheckConstraint("CK_ProcesosDescongestion_Codigo", "[Codigo] NOT LIKE '%[^0-9]%' AND LEN([Codigo]) = 23");
                    table.CheckConstraint("CK_ProcesosDescongestion_EstadoEnvio", "[EstadoEnvio] IN ('Pendiente', 'Enviado')");
                    table.CheckConstraint("CK_ProcesosDescongestion_EstadoProceso", "[EstadoProceso] IN ('Admitida o libra mandamiento', 'Integrada la litis', 'Para señalar fecha de audiencia', 'Con fecha para audiencia inicial, de instrucción y juzgamiento', 'Decreta pruebas y señala fecha de audiencia', 'En estado de fallo', 'Para trámite de apelación')");
                    table.ForeignKey(
                        name: "FK_ProcesosDescongestion_MedidasDescongestion_MedidaId",
                        column: x => x.MedidaId,
                        principalTable: "MedidasDescongestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcesosDescongestion_MedidasDistribuciones_DistribucionId",
                        column: x => x.DistribucionId,
                        principalTable: "MedidasDistribuciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcesosDescongestion_Usuarios_EnviadoPorUsuarioId",
                        column: x => x.EnviadoPorUsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProcesosPartes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProcesoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TipoPersona = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PrimerNombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    SegundoNombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    PrimerApellido = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    SegundoApellido = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    RazonSocial = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CorreoElectronico = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcesosPartes", x => x.Id);
                    table.CheckConstraint("CK_ProcesosPartes_Rol", "[Rol] IN ('Demandante', 'Demandado')");
                    table.CheckConstraint("CK_ProcesosPartes_TipoPersona", "[TipoPersona] IN ('Natural', 'Juridica')");
                    table.ForeignKey(
                        name: "FK_ProcesosPartes_ProcesosDescongestion_ProcesoId",
                        column: x => x.ProcesoId,
                        principalTable: "ProcesosDescongestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProcesosDescongestion_DistribucionId",
                table: "ProcesosDescongestion",
                column: "DistribucionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcesosDescongestion_EnviadoPorUsuarioId",
                table: "ProcesosDescongestion",
                column: "EnviadoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcesosDescongestion_MedidaDistribucion",
                table: "ProcesosDescongestion",
                columns: new[] { "MedidaId", "DistribucionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcesosDescongestion_MedidaEstado",
                table: "ProcesosDescongestion",
                columns: new[] { "MedidaId", "EstadoEnvio" });

            migrationBuilder.CreateIndex(
                name: "UX_ProcesosDescongestion_Codigo",
                table: "ProcesosDescongestion",
                column: "Codigo",
                unique: true,
                filter: "[Activo] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ProcesosPartes_ProcesoRolOrden",
                table: "ProcesosPartes",
                columns: new[] { "ProcesoId", "Rol", "Orden" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcesosPartes");

            migrationBuilder.DropTable(
                name: "ProcesosDescongestion");
        }
    }
}
