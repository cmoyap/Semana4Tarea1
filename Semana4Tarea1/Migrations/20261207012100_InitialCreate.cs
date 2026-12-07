using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Semana4Tarea1.Migrations;

/// <inheritdoc />
public partial class _20261207012100_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categoria",
            columns: table => new
            {
                CategoriaId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Descripcion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categoria", x => x.CategoriaId);
            });

        migrationBuilder.CreateTable(
            name: "Cliente",
            columns: table => new
            {
                ClienteId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Identificacion = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                NombreCompleto = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Correo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                Telefono = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cliente", x => x.ClienteId);
            });

        migrationBuilder.CreateTable(
            name: "Proveedor",
            columns: table => new
            {
                ProveedorId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Ruc = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                RazonSocial = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Telefono = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                Email = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Proveedor", x => x.ProveedorId);
            });

        migrationBuilder.CreateTable(
            name: "Producto",
            columns: table => new
            {
                ProductoId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                PrecioUnitario = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                CategoriaId = table.Column<int>(type: "integer", nullable: false),
                ProveedorId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Producto", x => x.ProductoId);
                table.CheckConstraint("CK_Producto_PrecioUnitario", "\"PrecioUnitario\" > 0");
                table.ForeignKey(
                    name: "FK_Producto_Categoria",
                    column: x => x.CategoriaId,
                    principalTable: "Categoria",
                    principalColumn: "CategoriaId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Producto_Proveedor",
                    column: x => x.ProveedorId,
                    principalTable: "Proveedor",
                    principalColumn: "ProveedorId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Pedido",
            columns: table => new
            {
                PedidoId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ClienteId = table.Column<int>(type: "integer", nullable: false),
                ProductoId = table.Column<int>(type: "integer", nullable: false),
                Cantidad = table.Column<int>(type: "integer", nullable: false),
                FechaPedido = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pedido", x => x.PedidoId);
                table.CheckConstraint("CK_Pedido_Cantidad", "\"Cantidad\" > 0");
                table.ForeignKey(
                    name: "FK_Pedido_Cliente",
                    column: x => x.ClienteId,
                    principalTable: "Cliente",
                    principalColumn: "ClienteId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Pedido_Producto",
                    column: x => x.ProductoId,
                    principalTable: "Producto",
                    principalColumn: "ProductoId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "UQ_Categoria_Codigo",
            table: "Categoria",
            column: "Codigo",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UQ_Cliente_Identificacion",
            table: "Cliente",
            column: "Identificacion",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Pedido_ClienteId",
            table: "Pedido",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Pedido_ProductoId",
            table: "Pedido",
            column: "ProductoId");

        migrationBuilder.CreateIndex(
            name: "IX_Producto_CategoriaId",
            table: "Producto",
            column: "CategoriaId");

        migrationBuilder.CreateIndex(
            name: "IX_Producto_ProveedorId",
            table: "Producto",
            column: "ProveedorId");

        migrationBuilder.CreateIndex(
            name: "UQ_Proveedor_Ruc",
            table: "Proveedor",
            column: "Ruc",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Pedido");

        migrationBuilder.DropTable(
            name: "Cliente");

        migrationBuilder.DropTable(
            name: "Producto");

        migrationBuilder.DropTable(
            name: "Categoria");

        migrationBuilder.DropTable(
            name: "Proveedor");
    }
}
