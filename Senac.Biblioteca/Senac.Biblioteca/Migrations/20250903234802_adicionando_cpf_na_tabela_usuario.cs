using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Senac.Biblioteca.Migrations
{
    /// <inheritdoc />
    public partial class adicionando_cpf_na_tabela_usuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cpf",
                table: "usuario",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cpf",
                table: "usuario");
        }
    }
}
