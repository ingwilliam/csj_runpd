using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablasMedidasDescongestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MedidasDescongestion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsejoSeccionalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AcuerdoNumero = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AcuerdoAnio = table.Column<int>(type: "int", nullable: false),
                    AcuerdoArchivo = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    FechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaFin = table.Column<DateOnly>(type: "date", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ResolucionNumero = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ResolucionAnio = table.Column<int>(type: "int", nullable: true),
                    ResolucionArchivo = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    FechaRegistroUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreadoPorUsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedidasDescongestion", x => x.Id);
                    table.CheckConstraint("CK_MedidasDescongestion_Vigencia", "[FechaFin] > [FechaInicio]");
                    table.ForeignKey(
                        name: "FK_MedidasDescongestion_MaestraConsejosSeccionales_ConsejoSeccionalId",
                        column: x => x.ConsejoSeccionalId,
                        principalTable: "MaestraConsejosSeccionales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedidasDescongestion_Usuarios_CreadoPorUsuarioId",
                        column: x => x.CreadoPorUsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedidasAdministradores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedidaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DespachoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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

            migrationBuilder.CreateTable(
                name: "MedidasDistribuciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedidaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DespachoOrigenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DespachoDestinoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProcesosAutorizados = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedidasDistribuciones", x => x.Id);
                    table.CheckConstraint("CK_MedidasDistribuciones_OrigenDistintoDestino", "[DespachoOrigenId] <> [DespachoDestinoId]");
                    table.CheckConstraint("CK_MedidasDistribuciones_ProcesosPositivos", "[ProcesosAutorizados] > 0");
                    table.ForeignKey(
                        name: "FK_MedidasDistribuciones_Despachos_DespachoDestinoId",
                        column: x => x.DespachoDestinoId,
                        principalTable: "Despachos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedidasDistribuciones_Despachos_DespachoOrigenId",
                        column: x => x.DespachoOrigenId,
                        principalTable: "Despachos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedidasDistribuciones_MedidasDescongestion_MedidaId",
                        column: x => x.MedidaId,
                        principalTable: "MedidasDescongestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateIndex(
                name: "IX_MedidasDescongestion_ConsejoSeccionalId",
                table: "MedidasDescongestion",
                column: "ConsejoSeccionalId");

            migrationBuilder.CreateIndex(
                name: "IX_MedidasDescongestion_CreadoPorUsuarioId",
                table: "MedidasDescongestion",
                column: "CreadoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "UX_MedidasDescongestion_Acuerdo",
                table: "MedidasDescongestion",
                columns: new[] { "AcuerdoNumero", "AcuerdoAnio", "ConsejoSeccionalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedidasDistribuciones_DespachoDestinoId",
                table: "MedidasDistribuciones",
                column: "DespachoDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_MedidasDistribuciones_DespachoOrigenId",
                table: "MedidasDistribuciones",
                column: "DespachoOrigenId");

            migrationBuilder.CreateIndex(
                name: "UX_MedidasDistribuciones_Ruta",
                table: "MedidasDistribuciones",
                columns: new[] { "MedidaId", "DespachoOrigenId", "DespachoDestinoId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedidasAdministradores");

            migrationBuilder.DropTable(
                name: "MedidasDistribuciones");

            migrationBuilder.DropTable(
                name: "MedidasDescongestion");
        }
    }
}
