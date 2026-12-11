using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Runpd.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDespachoAUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DespachoId",
                table: "Usuarios",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_DespachoId",
                table: "Usuarios",
                column: "DespachoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Despachos_DespachoId",
                table: "Usuarios",
                column: "DespachoId",
                principalTable: "Despachos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Despachos_DespachoId",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_DespachoId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "DespachoId",
                table: "Usuarios");
        }
    }
}
