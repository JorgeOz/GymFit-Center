using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("sesiones")]
[Index("ActividadIdActividad", Name = "fk_Sesion_Actividad1_idx")]
[Index("EmpleadoIdUsuario", Name = "fk_Sesion_Empleado1_idx")]
[Index("SalaIdSala", Name = "fk_Sesion_Sala1_idx")]
public partial class Sesiones
{
    [Key]
    [Column("id_sesion")]
    public int IdSesion { get; set; }

    [Column("fecha", TypeName = "date")]
    public DateTime Fecha { get; set; }

    [Column("hora_inicio", TypeName = "time")]
    public TimeSpan HoraInicio { get; set; }

    [Column("hora_fin", TypeName = "time")]
    public TimeSpan HoraFin { get; set; }

    [Column("duracion")]
    public int Duracion { get; set; }

    [Column("plazas_totales")]
    public int PlazasTotales { get; set; }

    [Column("estado")]
    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [Column("Actividad_id_actividad")]
    public int ActividadIdActividad { get; set; }

    [Column("Empleado_id_usuario")]
    public int EmpleadoIdUsuario { get; set; }

    [Column("Sala_id_sala")]
    public int SalaIdSala { get; set; }

    [ForeignKey("ActividadIdActividad")]
    [InverseProperty("Sesiones")]
    public virtual Actividades ActividadIdActividadNavigation { get; set; } = null!;

    [ForeignKey("EmpleadoIdUsuario")]
    [InverseProperty("Sesiones")]
    public virtual Empleados EmpleadoIdUsuarioNavigation { get; set; } = null!;

    [InverseProperty("SesionIdSesionNavigation")]
    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();

    [ForeignKey("SalaIdSala")]
    [InverseProperty("Sesiones")]
    public virtual Salas SalaIdSalaNavigation { get; set; } = null!;
}
