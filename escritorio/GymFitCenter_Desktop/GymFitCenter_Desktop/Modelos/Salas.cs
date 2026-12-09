using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymFitCenter_Desktop.Modelos;

[Table("salas")]
[Index("GimnasioIdGimnasio", Name = "fk_Sala_Gimnasio1_idx")]
public partial class Salas
{
    [Key]
    [Column("id_sala")]
    public int IdSala { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [Column("aforo")]
    public int Aforo { get; set; }

    [Required]
    [Column("activo")]
    public bool? Activo { get; set; }

    [Column("Gimnasio_id_gimnasio")]
    public int GimnasioIdGimnasio { get; set; }

    [ForeignKey("GimnasioIdGimnasio")]
    [InverseProperty("Salas")]
    public virtual Gimnasios GimnasioIdGimnasioNavigation { get; set; } = null!;

    [InverseProperty("SalaIdSalaNavigation")]
    public virtual ICollection<Sesiones> Sesiones { get; set; } = new List<Sesiones>();
}
