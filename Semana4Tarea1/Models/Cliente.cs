using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Semana4Tarea1.Models;

/// <summary>
/// Entidad que representa a los clientes que realizan pedidos.
/// Tabla en PostgreSQL: Cliente (exactamente 5 columnas).
/// </summary>
public class Cliente
{
    /// <summary>Clave primaria (PK).</summary>
    [Key]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    /// <summary>Identificación del cliente (cédula de 10 o RUC de 13 dígitos).</summary>
    [Required(ErrorMessage = "La identificación es obligatoria.")]
    [StringLength(13, MinimumLength = 10, ErrorMessage = "La identificación debe tener entre 10 y 13 caracteres.")]
    [RegularExpression(@"^\d{10,13}$", ErrorMessage = "La identificación debe contener solo dígitos (10 a 13).")]
    [Display(Name = "Identificación")]
    public string Identificacion { get; set; } = string.Empty;

    /// <summary>Nombre completo del cliente.</summary>
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre completo no puede superar los 150 caracteres.")]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    /// <summary>Correo electrónico (opcional).</summary>
    [StringLength(120, ErrorMessage = "El correo no puede superar los 120 caracteres.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }

    /// <summary>Teléfono de contacto (opcional).</summary>
    [StringLength(15, ErrorMessage = "El teléfono no puede superar los 15 caracteres.")]
    [Phone(ErrorMessage = "El teléfono no tiene un formato válido.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    // ── Propiedad de navegación ──────────────────────────────────────────
    // NO representa una columna: se configura con Fluent API en la Etapa 3.
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
