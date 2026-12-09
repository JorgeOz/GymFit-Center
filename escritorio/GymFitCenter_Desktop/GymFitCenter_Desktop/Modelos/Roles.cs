using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("roles")]
[Index("Nombre", Name = "nombre_UNIQUE", IsUnique = true)]
public partial class Roles
{
    [Key]
    [Column("id_rol")]
    public int IdRol { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(250)]
    public string? Descripcion { get; set; }

    [InverseProperty("RolIdRolNavigation")]
    public virtual ICollection<Usuarios> Usuarios { get; set; } = new List<Usuarios>();

    [ForeignKey("RolIdRol")]
    [InverseProperty("RolIdRol")]
    public virtual ICollection<Permisos> PermisoIdPermiso { get; set; } = new List<Permisos>();
}
