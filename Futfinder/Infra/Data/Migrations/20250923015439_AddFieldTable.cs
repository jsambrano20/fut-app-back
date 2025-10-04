using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Futfinder.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "usuario_id",
                table: "time",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_time_usuario_id",
                table: "time",
                column: "usuario_id");

            migrationBuilder.AddForeignKey(
                name: "FK_time_usuario_usuario_id",
                table: "time",
                column: "usuario_id",
                principalTable: "usuario",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_time_usuario_usuario_id",
                table: "time");

            migrationBuilder.DropIndex(
                name: "IX_time_usuario_id",
                table: "time");

            migrationBuilder.DropColumn(
                name: "usuario_id",
                table: "time");
        }
    }
}
