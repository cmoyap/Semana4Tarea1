using Microsoft.EntityFrameworkCore;
using Semana4Tarea1.Models;

namespace Semana4Tarea1.Data;

/// <summary>
/// Contexto de EF Core para PostgreSQL del sistema de Gestión de Inventario y Pedidos.
/// Las propiedades de navegación se configuran aquí (Fluent API) y NO generan columnas:
/// cada tabla mantiene exactamente 5 columnas.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ════════════════════════════════════════════════════════════════
        // Categoria · 5 columnas: CategoriaId, Nombre, Descripcion, Codigo, Activo
        // ════════════════════════════════════════════════════════════════
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categoria");
            entity.HasKey(e => e.CategoriaId);

            entity.Property(e => e.Nombre).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Codigo).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Activo).HasDefaultValue(true);

            entity.HasIndex(e => e.Codigo)
                  .IsUnique()
                  .HasDatabaseName("UQ_Categoria_Codigo");
        });

        // ════════════════════════════════════════════════════════════════
        // Proveedor · 5 columnas: ProveedorId, Ruc, RazonSocial, Telefono, Email
        // ════════════════════════════════════════════════════════════════
        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.ToTable("Proveedor");
            entity.HasKey(e => e.ProveedorId);

            entity.Property(e => e.Ruc).HasMaxLength(13).IsRequired();
            entity.Property(e => e.RazonSocial).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Telefono).HasMaxLength(15);
            entity.Property(e => e.Email).HasMaxLength(120);

            entity.HasIndex(e => e.Ruc)
                  .IsUnique()
                  .HasDatabaseName("UQ_Proveedor_Ruc");
        });

        // ════════════════════════════════════════════════════════════════
        // Producto · 5 columnas: ProductoId, Nombre, PrecioUnitario, CategoriaId, ProveedorId
        // ════════════════════════════════════════════════════════════════
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Producto", table =>
                table.HasCheckConstraint("CK_Producto_PrecioUnitario", "\"PrecioUnitario\" > 0"));
            entity.HasKey(e => e.ProductoId);

            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PrecioUnitario).HasPrecision(10, 2);

            // Relación N:1 con Categoria (FK CategoriaId, ya es una de las 5 columnas)
            entity.HasOne(e => e.Categoria)
                  .WithMany(c => c.Productos)
                  .HasForeignKey(e => e.CategoriaId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("FK_Producto_Categoria");

            // Relación N:1 con Proveedor (FK ProveedorId, ya es una de las 5 columnas)
            entity.HasOne(e => e.Proveedor)
                  .WithMany(p => p.Productos)
                  .HasForeignKey(e => e.ProveedorId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("FK_Producto_Proveedor");
        });

        // ════════════════════════════════════════════════════════════════
        // Cliente · 5 columnas: ClienteId, Identificacion, NombreCompleto, Correo, Telefono
        // ════════════════════════════════════════════════════════════════
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Cliente");
            entity.HasKey(e => e.ClienteId);

            entity.Property(e => e.Identificacion).HasMaxLength(13).IsRequired();
            entity.Property(e => e.NombreCompleto).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Correo).HasMaxLength(120);
            entity.Property(e => e.Telefono).HasMaxLength(15);

            entity.HasIndex(e => e.Identificacion)
                  .IsUnique()
                  .HasDatabaseName("UQ_Cliente_Identificacion");
        });

        // ════════════════════════════════════════════════════════════════
        // Pedido · 5 columnas: PedidoId, ClienteId, ProductoId, Cantidad, FechaPedido
        // ════════════════════════════════════════════════════════════════
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedido", table =>
                table.HasCheckConstraint("CK_Pedido_Cantidad", "\"Cantidad\" > 0"));
            entity.HasKey(e => e.PedidoId);

            entity.Property(e => e.FechaPedido).HasDefaultValueSql("now()");

            // Relación N:1 con Cliente (FK ClienteId, ya es una de las 5 columnas)
            entity.HasOne(e => e.Cliente)
                  .WithMany(c => c.Pedidos)
                  .HasForeignKey(e => e.ClienteId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("FK_Pedido_Cliente");

            // Relación N:1 con Producto (FK ProductoId, ya es una de las 5 columnas)
            entity.HasOne(e => e.Producto)
                  .WithMany(p => p.Pedidos)
                  .HasForeignKey(e => e.ProductoId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("FK_Pedido_Producto");
        });
    }
}
