using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("bonos_clientes")]
[Index("ClientesIdUsuario", Name = "fk_Bonos_Clientes_Clientes1_idx")]
[Index("PagosIdPago", Name = "fk_Bonos_Clientes_Pagos1_idx")]
[Index("TiposBonosIdTipoBono", Name = "fk_Bonos_Clientes_Tipos_Bonos1_idx")]
public partial class BonosClientes
{
    [Key]
    [Column("id_bono")]
    public int IdBono { get; set; }

    [Column("clases_consumidas")]
    public int ClasesConsumidas { get; set; }

    [Column("estado")]
    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [Column("fecha_compra", TypeName = "datetime")]
    public DateTime FechaCompra { get; set; }

    [Column("fecha_caducidad", TypeName = "datetime")]
    public DateTime FechaCaducidad { get; set; }

    [Column("Clientes_id_usuario")]
    public int ClientesIdUsuario { get; set; }

    [Column("Pagos_id_pago")]
    public int PagosIdPago { get; set; }

    [Column("Tipos_Bonos_id_tipo_bono")]
    public int TiposBonosIdTipoBono { get; set; }

    [ForeignKey("ClientesIdUsuario")]
    [InverseProperty("BonosClientes")]
    public virtual Clientes ClientesIdUsuarioNavigation { get; set; } = null!;

    [ForeignKey("PagosIdPago")]
    [InverseProperty("BonosClientes")]
    public virtual Pagos PagosIdPagoNavigation { get; set; } = null!;

    [InverseProperty("BonosClientesIdBonoNavigation")]
    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();

    [ForeignKey("TiposBonosIdTipoBono")]
    [InverseProperty("BonosClientes")]
    public virtual TiposBonos TiposBonosIdTipoBonoNavigation { get; set; } = null!;
}
