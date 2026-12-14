using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace jogosmvc.Migrations
{
    public partial class AdicionarDadosJogo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "imagemUrl",
                table: "Jogos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tamanhoGb",
                table: "Jogos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "genero",
                table: "Jogos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "imagemUrl", table: "Jogos");
            migrationBuilder.DropColumn(name: "tamanhoGb", table: "Jogos");
            migrationBuilder.DropColumn(name: "genero", table: "Jogos");
        }
    }
}
