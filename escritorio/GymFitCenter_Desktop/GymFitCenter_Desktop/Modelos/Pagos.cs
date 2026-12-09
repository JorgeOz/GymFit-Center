using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("pagos")]
[Index("ClientesIdUsuario", Name = "fk_pagos_clientes1_idx")]
public partial class Pagos
{
    [Key]
    [Column("id_pago")]
    public int IdPago { get; set; }

    [Column("importe")]
    [Precision(6)]
    public decimal Importe { get; set; }

    [Column("concepto")]
    [StringLength(50)]
    public string Concepto { get; set; } = null!;

    [Column("fecha", TypeName = "date")]
    public DateTime Fecha { get; set; }

    [Column("metodo")]
    [StringLength(45)]
    public string Metodo { get; set; } = null!;

    [Column("clientes_id_usuario")]
    public int ClientesIdUsuario { get; set; }

    [InverseProperty("PagosIdPagoNavigation")]
    public virtual Bizums? Bizums { get; set; }

    [InverseProperty("PagosIdPagoNavigation")]
    public virtual ICollection<BonosClientes> BonosClientes { get; set; } = new List<BonosClientes>();

    [ForeignKey("ClientesIdUsuario")]
    [InverseProperty("Pagos")]
    public virtual Clientes ClientesIdUsuarioNavigation { get; set; } = null!;

    [InverseProperty("PagoIdPagoNavigation")]
    public virtual Efectivos? Efectivos { get; set; }

    [InverseProperty("PagosIdPagoNavigation")]
    public virtual ICollection<Pedidos> Pedidos { get; set; } = new List<Pedidos>();

    [InverseProperty("PagosIdPagoNavigation")]
    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();

    [InverseProperty("PagosIdPagoNavigation")]
    public virtual ICollection<Suscripciones> Suscripciones { get; set; } = new List<Suscripciones>();

    [InverseProperty("PagoIdPagoNavigation")]
    public virtual ICollection<Tarjetas> Tarjetas { get; set; } = new List<Tarjetas>();

    [InverseProperty("PagoIdPagoNavigation")]
    public virtual ICollection<Transferencias> Transferencias { get; set; } = new List<Transferencias>();
}
