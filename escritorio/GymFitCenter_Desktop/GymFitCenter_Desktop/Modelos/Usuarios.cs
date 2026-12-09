using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("usuarios")]
[Index("Dni", Name = "dni_UNIQUE", IsUnique = true)]
[Index("Email", Name = "email_UNIQUE", IsUnique = true)]
[Index("RolIdRol", Name = "fk_Usuario_Rol_idx")]
public partial class Usuarios
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("apellidos")]
    [StringLength(50)]
    public string Apellidos { get; set; } = null!;

    [Column("fecha_nacimiento", TypeName = "date")]
    public DateTime FechaNacimiento { get; set; }

    [Column("telefono")]
    [StringLength(15)]
    public string Telefono { get; set; } = null!;

    [Column("direccion")]
    [StringLength(150)]
    public string Direccion { get; set; } = null!;

    [Column("dni")]
    [StringLength(9)]
    public string Dni { get; set; } = null!;

    [Column("email")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Column("password")]
    [StringLength(100)]
    public string Password { get; set; } = null!;

    [Required]
    [Column("activo")]
    public bool? Activo { get; set; }

    [Column("url_imagen")]
    [StringLength(255)]
    public string? UrlImagen { get; set; }

    [Column("fecha_alta", TypeName = "datetime")]
    public DateTime? FechaAlta { get; set; }

    [Column("fecha_ultima_modificacion", TypeName = "datetime")]
    public DateTime? FechaUltimaModificacion { get; set; }

    [Column("tipo")]
    [StringLength(20)]
    public string? Tipo { get; set; }

    [Column("token_recuperacion")]
    [StringLength(255)]
    public string? TokenRecuperacion { get; set; }

    [Column("expiracion_token", TypeName = "datetime")]
    public DateTime? ExpiracionToken { get; set; }

    [Column("Rol_id_rol")]
    public int RolIdRol { get; set; }

    [InverseProperty("IdUsuarioNavigation")]
    public virtual Clientes? Clientes { get; set; }

    [InverseProperty("IdUsuarioNavigation")]
    public virtual Empleados? Empleados { get; set; }

    [ForeignKey("RolIdRol")]
    [InverseProperty("Usuarios")]
    public virtual Roles RolIdRolNavigation { get; set; } = null!;
}
