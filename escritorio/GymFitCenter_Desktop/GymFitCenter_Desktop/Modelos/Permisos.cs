using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("permisos")]
[Index("Nombre", Name = "nombre_UNIQUE", IsUnique = true)]
public partial class Permisos
{
    [Key]
    [Column("id_permiso")]
    public int IdPermiso { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(250)]
    public string? Descripcion { get; set; }

    [ForeignKey("PermisoIdPermiso")]
    [InverseProperty("PermisoIdPermiso")]
    public virtual ICollection<Roles> RolIdRol { get; set; } = new List<Roles>();
}
