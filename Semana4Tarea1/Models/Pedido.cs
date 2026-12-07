using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana4Tarea1.Models;

public class Pedido
{
    [Key]
    [Display(Name = "Pedido")]
    public int PedidoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [ForeignKey(nameof(ProductoId))]
    public Producto? Producto { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha del pedido")]
    public DateTimeOffset FechaPedido { get; set; } = DateTimeOffset.UtcNow;
}
