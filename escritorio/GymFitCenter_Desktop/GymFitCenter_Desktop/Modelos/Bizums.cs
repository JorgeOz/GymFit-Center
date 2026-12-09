using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("bizums")]
[Index("PagosIdPago", Name = "fk_Bizums_Pagos1_idx")]
public partial class Bizums
{
    [Column("num_telefono")]
    [StringLength(15)]
    public string NumTelefono { get; set; } = null!;

    [Key]
    [Column("Pagos_id_pago")]
    public int PagosIdPago { get; set; }

    [ForeignKey("PagosIdPago")]
    [InverseProperty("Bizums")]
    public virtual Pagos PagosIdPagoNavigation { get; set; } = null!;
}
