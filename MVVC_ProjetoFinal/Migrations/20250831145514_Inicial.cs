using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVVC_ProjetoFinal.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InformacaoSmartphone",
                table: "Smartphones");

            migrationBuilder.DropColumn(
                name: "NomeSmartphone",
                table: "Smartphones");

            migrationBuilder.DropColumn(
                name: "Preço",
                table: "Smartphones");

            migrationBuilder.RenameColumn(
                name: "Armazenamento",
                table: "Smartphones",
                newName: "Armazenamento interno");

            migrationBuilder.AlterColumn<string>(
                name: "Marca",
                table: "Smartphones",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Cor",
                table: "Smartphones",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Armazenamento interno",
                table: "Smartphones",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Nome do Smartphone",
                table: "Smartphones",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Preço da Compra",
                table: "Smartphones",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Preço da Venda",
                table: "Smartphones",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Sistema de Operação",
                table: "Smartphones",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Unidades do stock",
                table: "Smartphones",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nome do Smartphone",
                table: "Smartphones");

            migrationBuilder.DropColumn(
                name: "Preço da Compra",
                table: "Smartphones");

            migrationBuilder.DropColumn(
                name: "Preço da Venda",
                table: "Smartphones");

            migrationBuilder.DropColumn(
                name: "Sistema de Operação",
                table: "Smartphones");

            migrationBuilder.DropColumn(
                name: "Unidades do stock",
                table: "Smartphones");

            migrationBuilder.RenameColumn(
                name: "Armazenamento interno",
                table: "Smartphones",
                newName: "Armazenamento");

            migrationBuilder.AlterColumn<string>(
                name: "Marca",
                table: "Smartphones",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Cor",
                table: "Smartphones",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Armazenamento",
                table: "Smartphones",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "InformacaoSmartphone",
                table: "Smartphones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NomeSmartphone",
                table: "Smartphones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Preço",
                table: "Smartphones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
