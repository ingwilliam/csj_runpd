using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class DespachoUnicoPorAdministrador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_DespachoId",
                table: "Usuarios");

            migrationBuilder.CreateIndex(
                name: "UX_Usuarios_DespachoId",
                table: "Usuarios",
                column: "DespachoId",
                unique: true,
                filter: "[DespachoId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Usuarios_DespachoId",
                table: "Usuarios");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_DespachoId",
                table: "Usuarios",
                column: "DespachoId");
        }
    }
}
