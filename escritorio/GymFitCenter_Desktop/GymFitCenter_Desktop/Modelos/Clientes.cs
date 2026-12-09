using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("clientes")]
[Index("IdUsuario", Name = "fk_Cliente_Usuario1_idx")]
public partial class Clientes
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("fecha_baja", TypeName = "date")]
    public DateTime? FechaBaja { get; set; }

    [InverseProperty("ClientesIdUsuarioNavigation")]
    public virtual ICollection<BonosClientes> BonosClientes { get; set; } = new List<BonosClientes>();

    [ForeignKey("IdUsuario")]
    [InverseProperty("Clientes")]
    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

    [InverseProperty("ClientesIdUsuarioNavigation")]
    public virtual ICollection<Pagos> Pagos { get; set; } = new List<Pagos>();

    [InverseProperty("ClientesIdUsuarioNavigation")]
    public virtual ICollection<Pedidos> Pedidos { get; set; } = new List<Pedidos>();

    [InverseProperty("ClienteIdUsuarioNavigation")]
    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();

    [InverseProperty("ClienteIdUsuarioNavigation")]
    public virtual ICollection<Suscripciones> Suscripciones { get; set; } = new List<Suscripciones>();
}
