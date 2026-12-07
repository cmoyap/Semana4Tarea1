using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Semana4Tarea1.Models;

public class Proveedor
{
    [Key]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "El RUC es obligatorio.")]
    [StringLength(13, MinimumLength = 13, ErrorMessage = "El RUC debe tener 13 caracteres.")]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "El RUC debe contener exactamente 13 dígitos numéricos.")]
    [Display(Name = "RUC")]
    public string Ruc { get; set; } = string.Empty;

    [Required(ErrorMessage = "La razón social es obligatoria.")]
    [StringLength(150, ErrorMessage = "La razón social no puede superar los 150 caracteres.")]
    [Display(Name = "Razón social")]
    public string RazonSocial { get; set; } = string.Empty;

    [StringLength(15, ErrorMessage = "El teléfono no puede superar los 15 caracteres.")]
    [Phone(ErrorMessage = "El teléfono no tiene un formato válido.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(120, ErrorMessage = "El correo no puede superar los 120 caracteres.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [Display(Name = "Correo electrónico")]
    public string? Email { get; set; }

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
