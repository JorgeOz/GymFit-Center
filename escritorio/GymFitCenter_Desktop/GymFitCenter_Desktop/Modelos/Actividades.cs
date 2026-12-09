using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("actividades")]
[Index("TarifaActividadIdTarifaActividad", Name = "fk_Actividad_Tarifa_Actividad1_idx")]
[Index("TipoActividadIdTipo", Name = "fk_Actividad_Tipo_Actividad1_idx")]
[Index("Nombre", Name = "nombre_UNIQUE", IsUnique = true)]
public partial class Actividades
{
    [Key]
    [Column("id_actividad")]
    public int IdActividad { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Required]
    [Column("activo")]
    public bool? Activo { get; set; }

    [Column("descripcion")]
    [StringLength(250)]
    public string? Descripcion { get; set; }

    [Column("Tipo_Actividad_id_tipo")]
    public int TipoActividadIdTipo { get; set; }

    [Column("Tarifa_Actividad_id_tarifa_actividad")]
    public int TarifaActividadIdTarifaActividad { get; set; }

    [InverseProperty("ActividadIdActividadNavigation")]
    public virtual ICollection<Sesiones> Sesiones { get; set; } = new List<Sesiones>();

    [ForeignKey("TarifaActividadIdTarifaActividad")]
    [InverseProperty("Actividades")]
    public virtual TarifasActividades TarifaActividadIdTarifaActividadNavigation { get; set; } = null!;

    [ForeignKey("TipoActividadIdTipo")]
    [InverseProperty("Actividades")]
    public virtual TiposActividades TipoActividadIdTipoNavigation { get; set; } = null!;
}
