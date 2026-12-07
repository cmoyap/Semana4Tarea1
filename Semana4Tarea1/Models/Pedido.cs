using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana4Tarea1.Models;

/// <summary>
/// Entidad que registra la compra de un producto por parte de un cliente.
/// Tabla en PostgreSQL: Pedido (exactamente 5 columnas: PK + 2 FK).
/// </summary>
public class Pedido
{
    /// <summary>Clave primaria (PK).</summary>
    [Key]
    [Display(Name = "Pedido")]
    public int PedidoId { get; set; }

    /// <summary>Clave foránea (FK) hacia Cliente.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    /// <summary>Navegación hacia Cliente. No genera columna.</summary>
    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    /// <summary>Clave foránea (FK) hacia Producto.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    /// <summary>Navegación hacia Producto. No genera columna.</summary>
    [ForeignKey(nameof(ProductoId))]
    public Producto? Producto { get; set; }

    /// <summary>Cantidad de unidades pedidas.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; }

    /// <summary>Fecha y hora del pedido (se almacena en UTC / timestamptz).</summary>
    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha del pedido")]
    public DateTimeOffset FechaPedido { get; set; } = DateTimeOffset.UtcNow;
}
