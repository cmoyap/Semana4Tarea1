using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana4Tarea1.Models;

/// <summary>
/// Entidad que representa los productos del inventario.
/// Tabla en PostgreSQL: Producto (exactamente 5 columnas: PK + 2 FK).
/// </summary>
public class Producto
{
    /// <summary>Clave primaria (PK).</summary>
    [Key]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    /// <summary>Nombre del producto.</summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Precio unitario del producto.</summary>
    [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El precio debe estar entre 0.01 y 99,999,999.99.")]
    [DataType(DataType.Currency)]
    [Display(Name = "Precio unitario")]
    public decimal PrecioUnitario { get; set; }

    /// <summary>Clave foránea (FK) hacia Categoria.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    /// <summary>Navegación hacia Categoria. No genera columna.</summary>
    [ForeignKey(nameof(CategoriaId))]
    public Categoria? Categoria { get; set; }

    /// <summary>Clave foránea (FK) hacia Proveedor.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un proveedor.")]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    /// <summary>Navegación hacia Proveedor. No genera columna.</summary>
    [ForeignKey(nameof(ProveedorId))]
    public Proveedor? Proveedor { get; set; }

    // ── Propiedad de navegación ──────────────────────────────────────────
    // NO representa una columna: se configura con Fluent API en la Etapa 3.
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
