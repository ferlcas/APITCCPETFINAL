using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AdocaoPet.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_USUARIOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cpf = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TipoUsuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_USUARIOS", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TB_USUARIOS",
                columns: new[] { "Id", "Cidade", "Cpf", "DataCadastro", "Email", "Nome", "Telefone", "TipoUsuario" },
                values: new object[,]
                {
                    { 1, "São Paulo", "12345678901", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lucas@email.com", "Lucas", "11999990001", 1 },
                    { 2, "Campinas", "10987654321", new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vinicius@email.com", "Vinicius", "11999990002", 2 },
                    { 3, "Santos", "11122233344", new DateTime(2025, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Guilherme@email.com", "Guilherme", "11999990003", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_USUARIOS");
        }
    }
}
