using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[PrimaryKey("PedidoIdPedido", "ProductoIdProducto")]
[Table("pedidos_productos")]
[Index("PedidoIdPedido", Name = "fk_Pedido_has_Productos_Pedido1_idx")]
[Index("ProductoIdProducto", Name = "fk_Pedido_has_Productos_Productos1_idx")]
public partial class PedidosProductos
{
    [Key]
    [Column("Pedido_id_pedido")]
    public int PedidoIdPedido { get; set; }

    [Key]
    [Column("Producto_id_producto")]
    public int ProductoIdProducto { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [ForeignKey("PedidoIdPedido")]
    [InverseProperty("PedidosProductos")]
    public virtual Pedidos PedidoIdPedidoNavigation { get; set; } = null!;

    [ForeignKey("ProductoIdProducto")]
    [InverseProperty("PedidosProductos")]
    public virtual Productos ProductoIdProductoNavigation { get; set; } = null!;
}
