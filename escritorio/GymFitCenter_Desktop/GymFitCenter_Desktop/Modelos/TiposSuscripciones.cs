using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("tipos_suscripciones")]
[Index("Nombre", Name = "nombre_UNIQUE", IsUnique = true)]
public partial class TiposSuscripciones
{
    [Key]
    [Column("id_tipo_suscripcion")]
    public int IdTipoSuscripcion { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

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

    [InverseProperty("TipoSuscripcionIdTipoSuscripcionNavigation")]
    public virtual ICollection<Suscripciones> Suscripciones { get; set; } = new List<Suscripciones>();
}
