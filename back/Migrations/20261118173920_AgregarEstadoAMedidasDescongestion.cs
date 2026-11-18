using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEstadoAMedidasDescongestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_MedidasDescongestion_Acuerdo",
                table: "MedidasDescongestion");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "MedidasDescongestion",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Creada");

            // El CHECK va antes que el índice: ambos dependen de la columna ya creada.
            migrationBuilder.AddCheckConstraint(
                name: "CK_MedidasDescongestion_Estado",
                table: "MedidasDescongestion",
                sql: "[Estado] IN ('Creada', 'Notificada', 'Anulada')");

            migrationBuilder.CreateIndex(
                name: "UX_MedidasDescongestion_Acuerdo",
                table: "MedidasDescongestion",
                columns: new[] { "AcuerdoNumero", "AcuerdoAnio", "ConsejoSeccionalId" },
                unique: true,
                filter: "[Estado] <> 'Anulada'");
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
                name: "Estado",
                table: "MedidasDescongestion");

            migrationBuilder.CreateIndex(
                name: "UX_MedidasDescongestion_Acuerdo",
                table: "MedidasDescongestion",
                columns: new[] { "AcuerdoNumero", "AcuerdoAnio", "ConsejoSeccionalId" },
                unique: true);
        }
    }
}
