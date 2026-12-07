using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Semana4Tarea1.Models;

/// <summary>
/// Entidad que clasifica los productos del inventario.
/// Tabla en PostgreSQL: Categoria (exactamente 5 columnas).
/// </summary>
public class Categoria
{
    /// <summary>Clave primaria (PK).</summary>
    [Key]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    /// <summary>Nombre de la categoría.</summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80, ErrorMessage = "El nombre no puede superar los 80 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Descripción opcional de la categoría.</summary>
    [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    /// <summary>Código único de identificación.</summary>
    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(20, ErrorMessage = "El código no puede superar los 20 caracteres.")]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    /// <summary>Indica si la categoría está habilitada.</summary>
    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;

    // ── Propiedad de navegación ──────────────────────────────────────────
    // NO representa una columna: EF Core no la mapea por convención y la
    // relación se configura con Fluent API en AppDbContext (Etapa 3).
    // No se usa [NotMapped] porque eso haría que EF deje de reconocer el
    // lado inverso de la relación y se perdería el uso de Include().
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
