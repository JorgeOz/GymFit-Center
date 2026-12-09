using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("tipos_bonos")]
[Index("Nombre", Name = "nombre_UNIQUE", IsUnique = true)]
public partial class TiposBonos
{
    [Key]
    [Column("id_tipo_bono")]
    public int IdTipoBono { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("clases_totales")]
    public int ClasesTotales { get; set; }

    [Column("dias_validez")]
    public int DiasValidez { get; set; }

    [Column("precio")]
    [Precision(6)]
    public decimal Precio { get; set; }

    [Required]
    [Column("activo")]
    public bool? Activo { get; set; }

    [Column("descripcion")]
    [StringLength(250)]
    public string? Descripcion { get; set; }

    [InverseProperty("TiposBonosIdTipoBonoNavigation")]
    public virtual ICollection<BonosClientes> BonosClientes { get; set; } = new List<BonosClientes>();
}
