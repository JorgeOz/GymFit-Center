using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("productos")]
public partial class Productos
{
    [Key]
    [Column("id_producto")]
    public int IdProducto { get; set; }

    [Column("precio")]
    [Precision(6)]
    public decimal Precio { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("descripcion")]
    [StringLength(250)]
    public string Descripcion { get; set; } = null!;

    [Column("url_imagen")]
    [StringLength(255)]
    public string? UrlImagen { get; set; }

    [InverseProperty("ProductoIdProductoNavigation")]
    public virtual ICollection<PedidosProductos> PedidosProductos { get; set; } = new List<PedidosProductos>();
}
