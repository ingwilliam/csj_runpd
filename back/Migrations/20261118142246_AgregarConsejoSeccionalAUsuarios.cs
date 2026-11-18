using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarConsejoSeccionalAUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ConsejoSeccionalId",
                table: "Usuarios",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_ConsejoSeccionalId",
                table: "Usuarios",
                column: "ConsejoSeccionalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_MaestraConsejosSeccionales_ConsejoSeccionalId",
                table: "Usuarios",
                column: "ConsejoSeccionalId",
                principalTable: "MaestraConsejosSeccionales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_MaestraConsejosSeccionales_ConsejoSeccionalId",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_ConsejoSeccionalId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "ConsejoSeccionalId",
                table: "Usuarios");
        }
    }
}
