using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("auditoria_empleados")]
[Index("EmpleadosIdUsuario", Name = "fk_Auditoria_Empleados_Empleados1_idx")]
public partial class AuditoriaEmpleados
{
    [Key]
    [Column("id_log")]
    public int IdLog { get; set; }

    [Column("accion")]
    [StringLength(50)]
    public string Accion { get; set; } = null!;

    [Column("tabla_afectada")]
    [StringLength(50)]
    public string TablaAfectada { get; set; } = null!;

    [Column("fecha_hora", TypeName = "datetime")]
    public DateTime FechaHora { get; set; }

    [Column("descripcion")]
    [StringLength(250)]
    public string Descripcion { get; set; } = null!;

    [Column("Empleados_id_usuario")]
    public int EmpleadosIdUsuario { get; set; }

    [ForeignKey("EmpleadosIdUsuario")]
    [InverseProperty("AuditoriaEmpleados")]
    public virtual Empleados EmpleadosIdUsuarioNavigation { get; set; } = null!;
}
