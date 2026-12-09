using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("reservas")]
[Index("ClienteIdUsuario", Name = "fk_Reserva_Cliente1_idx")]
[Index("SesionIdSesion", Name = "fk_Reserva_Sesion1_idx")]
[Index("BonosClientesIdBono", Name = "fk_Reservas_Bonos_Clientes1_idx")]
[Index("PagosIdPago", Name = "fk_Reservas_Pagos1_idx")]
public partial class Reservas
{
    [Key]
    [Column("id_reserva")]
    public int IdReserva { get; set; }

    [Column("fecha", TypeName = "datetime")]
    public DateTime Fecha { get; set; }

    [Column("estado")]
    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [Column("Sesion_id_sesion")]
    public int SesionIdSesion { get; set; }

    [Column("Cliente_id_usuario")]
    public int ClienteIdUsuario { get; set; }

    [Column("Bonos_Clientes_id_bono")]
    public int? BonosClientesIdBono { get; set; }

    [Column("Pagos_id_pago")]
    public int? PagosIdPago { get; set; }

    [ForeignKey("BonosClientesIdBono")]
    [InverseProperty("Reservas")]
    public virtual BonosClientes? BonosClientesIdBonoNavigation { get; set; }

    [ForeignKey("ClienteIdUsuario")]
    [InverseProperty("Reservas")]
    public virtual Clientes ClienteIdUsuarioNavigation { get; set; } = null!;

    [ForeignKey("PagosIdPago")]
    [InverseProperty("Reservas")]
    public virtual Pagos? PagosIdPagoNavigation { get; set; }

    [ForeignKey("SesionIdSesion")]
    [InverseProperty("Reservas")]
    public virtual Sesiones SesionIdSesionNavigation { get; set; } = null!;
}
