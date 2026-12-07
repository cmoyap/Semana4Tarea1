using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Semana4Tarea1.Data;

#nullable disable

namespace Semana4Tarea1.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261207012100_InitialCreate")]
partial class _20261207012100_InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "11.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("Semana4Tarea1.Models.Categoria", b =>
            {
                var categoriaId = b.Property<int>("CategoriaId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer");

                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(categoriaId);

                b.Property<bool>("Activo")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("boolean")
                    .HasDefaultValue(true);

                b.Property<string>("Codigo")
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnType("character varying(20)");

                b.Property<string>("Descripcion")
                    .HasMaxLength(250)
                    .HasColumnType("character varying(250)");

                b.Property<string>("Nombre")
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnType("character varying(80)");

                b.HasKey("CategoriaId");

                b.HasIndex("Codigo")
                    .IsUnique()
                    .HasDatabaseName("UQ_Categoria_Codigo");

                b.ToTable("Categoria");
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Cliente", b =>
            {
                var clienteId = b.Property<int>("ClienteId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer");

                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(clienteId);

                b.Property<string>("Correo")
                    .HasMaxLength(120)
                    .HasColumnType("character varying(120)");

                b.Property<string>("Identificacion")
                    .IsRequired()
                    .HasMaxLength(13)
                    .HasColumnType("character varying(13)");

                b.Property<string>("NombreCompleto")
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnType("character varying(150)");

                b.Property<string>("Telefono")
                    .HasMaxLength(15)
                    .HasColumnType("character varying(15)");

                b.HasKey("ClienteId");

                b.HasIndex("Identificacion")
                    .IsUnique()
                    .HasDatabaseName("UQ_Cliente_Identificacion");

                b.ToTable("Cliente");
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Pedido", b =>
            {
                var pedidoId = b.Property<int>("PedidoId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer");

                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(pedidoId);

                b.Property<int>("Cantidad")
                    .HasColumnType("integer");

                b.Property<int>("ClienteId")
                    .HasColumnType("integer");

                b.Property<DateTimeOffset>("FechaPedido")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("timestamp with time zone")
                    .HasDefaultValueSql("now()");

                b.Property<int>("ProductoId")
                    .HasColumnType("integer");

                b.HasKey("PedidoId");

                b.HasIndex("ClienteId");

                b.HasIndex("ProductoId");

                b.ToTable("Pedido", t =>
                    {
                        t.HasCheckConstraint("CK_Pedido_Cantidad", "\"Cantidad\" > 0");
                    });
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Producto", b =>
            {
                var productoId = b.Property<int>("ProductoId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer");

                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(productoId);

                b.Property<int>("CategoriaId")
                    .HasColumnType("integer");

                b.Property<string>("Nombre")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("character varying(100)");

                b.Property<decimal>("PrecioUnitario")
                    .HasPrecision(10, 2)
                    .HasColumnType("numeric(10,2)");

                b.Property<int>("ProveedorId")
                    .HasColumnType("integer");

                b.HasKey("ProductoId");

                b.HasIndex("CategoriaId");

                b.HasIndex("ProveedorId");

                b.ToTable("Producto", t =>
                    {
                        t.HasCheckConstraint("CK_Producto_PrecioUnitario", "\"PrecioUnitario\" > 0");
                    });
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Proveedor", b =>
            {
                var proveedorId = b.Property<int>("ProveedorId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer");

                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(proveedorId);

                b.Property<string>("Email")
                    .HasMaxLength(120)
                    .HasColumnType("character varying(120)");

                b.Property<string>("RazonSocial")
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnType("character varying(150)");

                b.Property<string>("Ruc")
                    .IsRequired()
                    .HasMaxLength(13)
                    .HasColumnType("character varying(13)");

                b.Property<string>("Telefono")
                    .HasMaxLength(15)
                    .HasColumnType("character varying(15)");

                b.HasKey("ProveedorId");

                b.HasIndex("Ruc")
                    .IsUnique()
                    .HasDatabaseName("UQ_Proveedor_Ruc");

                b.ToTable("Proveedor");
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Pedido", b =>
            {
                b.HasOne("Semana4Tarea1.Models.Cliente", "Cliente")
                    .WithMany("Pedidos")
                    .HasForeignKey("ClienteId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired()
                    .HasConstraintName("FK_Pedido_Cliente");

                b.HasOne("Semana4Tarea1.Models.Producto", "Producto")
                    .WithMany("Pedidos")
                    .HasForeignKey("ProductoId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired()
                    .HasConstraintName("FK_Pedido_Producto");

                b.Navigation("Cliente");

                b.Navigation("Producto");
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Producto", b =>
            {
                b.HasOne("Semana4Tarea1.Models.Categoria", "Categoria")
                    .WithMany("Productos")
                    .HasForeignKey("CategoriaId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired()
                    .HasConstraintName("FK_Producto_Categoria");

                b.HasOne("Semana4Tarea1.Models.Proveedor", "Proveedor")
                    .WithMany("Productos")
                    .HasForeignKey("ProveedorId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired()
                    .HasConstraintName("FK_Producto_Proveedor");

                b.Navigation("Categoria");

                b.Navigation("Proveedor");
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Categoria", b =>
            {
                b.Navigation("Productos");
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Cliente", b =>
            {
                b.Navigation("Pedidos");
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Producto", b =>
            {
                b.Navigation("Pedidos");
            });

        modelBuilder.Entity("Semana4Tarea1.Models.Proveedor", b =>
            {
                b.Navigation("Productos");
            });
#pragma warning restore 612, 618
    }
}
