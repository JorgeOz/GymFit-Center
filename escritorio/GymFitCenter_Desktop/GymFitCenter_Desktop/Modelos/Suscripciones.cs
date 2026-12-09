using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("suscripciones")]
[Index("ClienteIdUsuario", Name = "fk_Suscripcion_Cliente1_idx")]
[Index("TipoSuscripcionIdTipoSuscripcion", Name = "fk_Suscripcion_Tipo_Suscripcion1_idx")]
[Index("PagosIdPago", Name = "fk_Suscripciones_Pagos1_idx")]
public partial class Suscripciones
{
    [Key]
    [Column("id_suscripcion")]
    public int IdSuscripcion { get; set; }

    [Column("fecha_inicio", TypeName = "datetime")]
    public DateTime FechaInicio { get; set; }

    [Column("fecha_fin", TypeName = "datetime")]
    public DateTime FechaFin { get; set; }

    [Column("estado")]
    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [Column("Tipo_Suscripcion_id_tipo_suscripcion")]
    public int TipoSuscripcionIdTipoSuscripcion { get; set; }

    [Column("Cliente_id_usuario")]
    public int ClienteIdUsuario { get; set; }

    [Column("Pagos_id_pago")]
    public int PagosIdPago { get; set; }

    [ForeignKey("ClienteIdUsuario")]
    [InverseProperty("Suscripciones")]
    public virtual Clientes ClienteIdUsuarioNavigation { get; set; } = null!;

    [ForeignKey("PagosIdPago")]
    [InverseProperty("Suscripciones")]
    public virtual Pagos PagosIdPagoNavigation { get; set; } = null!;

    [ForeignKey("TipoSuscripcionIdTipoSuscripcion")]
    [InverseProperty("Suscripciones")]
    public virtual TiposSuscripciones TipoSuscripcionIdTipoSuscripcionNavigation { get; set; } = null!;
}
