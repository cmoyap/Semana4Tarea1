using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana4Tarea1.Models;

public class Producto
{
    [Key]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, 99999999.99, ErrorMessage = "El precio debe estar entre 0.01 y 99,999,999.99.")]
    [DataType(DataType.Currency)]
    [Display(Name = "Precio unitario")]
    public decimal PrecioUnitario { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    [ForeignKey(nameof(CategoriaId))]
    public Categoria? Categoria { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un proveedor.")]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    [ForeignKey(nameof(ProveedorId))]
    public Proveedor? Proveedor { get; set; }

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
