using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FractureCorp.Migrations
{
    /// <inheritdoc />
    public partial class CamposComercialesProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Calibre",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CantEmpaque",
                table: "Productos",
                type: "int",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DireccionProveedor",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Especialidad",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Iva",
                table: "Productos",
                type: "decimal(18,2)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LineaNegocio",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Marca",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Material",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreRegSanitario",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Peso",
                table: "Productos",
                type: "decimal(18,2)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pos",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Presentacion",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provedor",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TipoIva",
                table: "Productos",
                type: "decimal(18,2)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnidadMedida",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnidadVenta",
                table: "Productos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Calibre",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "CantEmpaque",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "DireccionProveedor",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Especialidad",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Iva",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "LineaNegocio",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Marca",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Material",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "NombreRegSanitario",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Peso",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Pos",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Presentacion",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Provedor",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "TipoIva",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "UnidadMedida",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "UnidadVenta",
                table: "Productos");
        }
    }
}
