using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("pedidos")]
[Index("ClientesIdUsuario", Name = "fk_Pedidos_Clientes1_idx")]
[Index("PagosIdPago", Name = "fk_Pedidos_Pagos1_idx")]
public partial class Pedidos
{
    [Key]
    [Column("id_pedido")]
    public int IdPedido { get; set; }

    [Column("estado")]
    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [Column("fecha_pedido", TypeName = "datetime")]
    public DateTime FechaPedido { get; set; }

    [Column("total_pedido")]
    [Precision(6)]
    public decimal TotalPedido { get; set; }

    [Column("Clientes_id_usuario")]
    public int ClientesIdUsuario { get; set; }

    [Column("Pagos_id_pago")]
    public int PagosIdPago { get; set; }

    [ForeignKey("ClientesIdUsuario")]
    [InverseProperty("Pedidos")]
    public virtual Clientes ClientesIdUsuarioNavigation { get; set; } = null!;

    [ForeignKey("PagosIdPago")]
    [InverseProperty("Pedidos")]
    public virtual Pagos PagosIdPagoNavigation { get; set; } = null!;

    [InverseProperty("PedidoIdPedidoNavigation")]
    public virtual ICollection<PedidosProductos> PedidosProductos { get; set; } = new List<PedidosProductos>();
}
