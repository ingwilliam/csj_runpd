using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarActivoAMedidasDescongestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_MedidasDescongestion_Acuerdo",
                table: "MedidasDescongestion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MedidasDescongestion_Estado",
                table: "MedidasDescongestion");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "MedidasDescongestion",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "UX_MedidasDescongestion_Acuerdo",
                table: "MedidasDescongestion",
                columns: new[] { "AcuerdoNumero", "AcuerdoAnio", "ConsejoSeccionalId" },
                unique: true,
                filter: "[Activo] = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MedidasDescongestion_Estado",
                table: "MedidasDescongestion",
                sql: "[Estado] IN ('Creada', 'Notificada', 'Inactiva')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_MedidasDescongestion_Acuerdo",
                table: "MedidasDescongestion");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MedidasDescongestion_Estado",
                table: "MedidasDescongestion");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "MedidasDescongestion");

            migrationBuilder.CreateIndex(
                name: "UX_MedidasDescongestion_Acuerdo",
                table: "MedidasDescongestion",
                columns: new[] { "AcuerdoNumero", "AcuerdoAnio", "ConsejoSeccionalId" },
                unique: true,
                filter: "[Estado] <> 'Anulada'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MedidasDescongestion_Estado",
                table: "MedidasDescongestion",
                sql: "[Estado] IN ('Creada', 'Notificada', 'Anulada')");
        }
    }
}
