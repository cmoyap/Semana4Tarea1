using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Semana4Tarea1.Models;

/// <summary>
/// Entidad que representa a los proveedores de productos.
/// Tabla en PostgreSQL: Proveedor (exactamente 5 columnas).
/// </summary>
public class Proveedor
{
    /// <summary>Clave primaria (PK).</summary>
    [Key]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    /// <summary>RUC (13 dígitos numéricos).</summary>
    [Required(ErrorMessage = "El RUC es obligatorio.")]
    [StringLength(13, MinimumLength = 13, ErrorMessage = "El RUC debe tener 13 caracteres.")]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "El RUC debe contener exactamente 13 dígitos numéricos.")]
    [Display(Name = "RUC")]
    public string Ruc { get; set; } = string.Empty;

    /// <summary>Razón social del proveedor.</summary>
    [Required(ErrorMessage = "La razón social es obligatoria.")]
    [StringLength(150, ErrorMessage = "La razón social no puede superar los 150 caracteres.")]
    [Display(Name = "Razón social")]
    public string RazonSocial { get; set; } = string.Empty;

    /// <summary>Teléfono de contacto (opcional).</summary>
    [StringLength(15, ErrorMessage = "El teléfono no puede superar los 15 caracteres.")]
    [Phone(ErrorMessage = "El teléfono no tiene un formato válido.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    /// <summary>Correo electrónico de contacto (opcional).</summary>
    [StringLength(120, ErrorMessage = "El correo no puede superar los 120 caracteres.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [Display(Name = "Correo electrónico")]
    public string? Email { get; set; }

    // ── Propiedad de navegación ──────────────────────────────────────────
    // NO representa una columna: se configura con Fluent API en la Etapa 3.
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
