using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[PrimaryKey("NumTarjeta", "PagoIdPago")]
[Table("tarjetas")]
[Index("PagoIdPago", Name = "fk_Tarjeta_Pago1_idx")]
public partial class Tarjetas
{
    [Key]
    [Column("num_tarjeta")]
    [StringLength(20)]
    public string NumTarjeta { get; set; } = null!;

    [Key]
    [Column("Pago_id_pago")]
    public int PagoIdPago { get; set; }

    [ForeignKey("PagoIdPago")]
    [InverseProperty("Tarjetas")]
    public virtual Pagos PagoIdPagoNavigation { get; set; } = null!;
}
