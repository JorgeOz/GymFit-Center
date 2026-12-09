using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("efectivos")]
public partial class Efectivos
{
    [Column("cambio")]
    [Precision(6)]
    public decimal Cambio { get; set; }

    [Key]
    [Column("Pago_id_pago")]
    public int PagoIdPago { get; set; }

    [ForeignKey("PagoIdPago")]
    [InverseProperty("Efectivos")]
    public virtual Pagos PagoIdPagoNavigation { get; set; } = null!;
}
