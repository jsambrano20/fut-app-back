using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Futfinder.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "time",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    localidade = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    escudo = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_time", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    provider_user_id = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "partida",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    mandante_id = table.Column<Guid>(type: "uuid", nullable: false),
                    visitante_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data_partida = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ocorreu = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    local = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    placar_mandante = table.Column<int>(type: "integer", nullable: true),
                    placar_visitante = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_partida", x => x.Id);
                    table.ForeignKey(
                        name: "FK_partida_time_mandante_id",
                        column: x => x.mandante_id,
                        principalTable: "time",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_partida_time_visitante_id",
                        column: x => x.visitante_id,
                        principalTable: "time",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_partida_mandante_id",
                table: "partida",
                column: "mandante_id");

            migrationBuilder.CreateIndex(
                name: "IX_partida_visitante_id",
                table: "partida",
                column: "visitante_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "partida");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "time");
        }
    }
}
