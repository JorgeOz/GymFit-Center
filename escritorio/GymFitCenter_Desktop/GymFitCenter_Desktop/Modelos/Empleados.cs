using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("empleados")]
[Index("GimnasioIdGimnasio", Name = "fk_Empleado_Gimnasio1_idx")]
[Index("IdUsuario", Name = "fk_Empleado_Usuario1_idx")]
[Index("Nuss", Name = "nss_UNIQUE", IsUnique = true)]
public partial class Empleados
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("nuss")]
    [StringLength(12)]
    public string Nuss { get; set; } = null!;

    [Column("cargo")]
    [StringLength(50)]
    public string Cargo { get; set; } = null!;

    [Column("turno")]
    [StringLength(20)]
    public string Turno { get; set; } = null!;

    [Column("Gimnasio_id_gimnasio")]
    public int GimnasioIdGimnasio { get; set; }

    [InverseProperty("EmpleadosIdUsuarioNavigation")]
    public virtual ICollection<AuditoriaEmpleados> AuditoriaEmpleados { get; set; } = new List<AuditoriaEmpleados>();

    [ForeignKey("GimnasioIdGimnasio")]
    [InverseProperty("Empleados")]
    public virtual Gimnasios GimnasioIdGimnasioNavigation { get; set; } = null!;

    [ForeignKey("IdUsuario")]
    [InverseProperty("Empleados")]
    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

    [InverseProperty("EmpleadoIdUsuarioNavigation")]
    public virtual ICollection<Sesiones> Sesiones { get; set; } = new List<Sesiones>();
}
