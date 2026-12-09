using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("tipos_actividades")]
[Index("Nombre", Name = "nombre_UNIQUE", IsUnique = true)]
public partial class TiposActividades
{
    [Key]
    [Column("id_tipo")]
    public int IdTipo { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [InverseProperty("TipoActividadIdTipoNavigation")]
    public virtual ICollection<Actividades> Actividades { get; set; } = new List<Actividades>();
}
