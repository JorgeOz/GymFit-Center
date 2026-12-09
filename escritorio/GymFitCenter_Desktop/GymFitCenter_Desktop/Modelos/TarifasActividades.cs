using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("tarifas_actividades")]
[Index("Nombre", Name = "nombre_UNIQUE", IsUnique = true)]
public partial class TarifasActividades
{
    [Key]
    [Column("id_tarifa_actividad")]
    public int IdTarifaActividad { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("precio")]
    [Precision(6)]
    public decimal Precio { get; set; }

    [InverseProperty("TarifaActividadIdTarifaActividadNavigation")]
    public virtual ICollection<Actividades> Actividades { get; set; } = new List<Actividades>();
}
