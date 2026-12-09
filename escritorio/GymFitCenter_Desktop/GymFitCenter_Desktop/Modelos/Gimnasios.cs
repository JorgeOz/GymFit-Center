using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("gimnasios")]
public partial class Gimnasios
{
    [Key]
    [Column("id_gimnasio")]
    public int IdGimnasio { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("ciudad")]
    [StringLength(50)]
    public string Ciudad { get; set; } = null!;

    [Column("direccion")]
    [StringLength(150)]
    public string Direccion { get; set; } = null!;

    [Required]
    [Column("activo")]
    public bool? Activo { get; set; }

    [InverseProperty("GimnasioIdGimnasioNavigation")]
    public virtual ICollection<Empleados> Empleados { get; set; } = new List<Empleados>();

    [InverseProperty("GimnasioIdGimnasioNavigation")]
    public virtual ICollection<Salas> Salas { get; set; } = new List<Salas>();
}
