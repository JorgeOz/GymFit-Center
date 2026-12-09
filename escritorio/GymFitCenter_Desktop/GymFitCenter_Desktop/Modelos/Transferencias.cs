using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[PrimaryKey("NumCuenta", "PagoIdPago")]
[Table("transferencias")]
[Index("PagoIdPago", Name = "fk_Transferencia_Pago1_idx")]
public partial class Transferencias
{
    [Key]
    [Column("num_cuenta")]
    [StringLength(34)]
    public string NumCuenta { get; set; } = null!;

    [Key]
    [Column("Pago_id_pago")]
    public int PagoIdPago { get; set; }

    [ForeignKey("PagoIdPago")]
    [InverseProperty("Transferencias")]
    public virtual Pagos PagoIdPagoNavigation { get; set; } = null!;
}
