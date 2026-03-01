using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DbModel.demoDb;

[Table("danza")]
[Index("IdTipo", Name = "fk_danza_tipo")]
public partial class Danza
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("id_tipo")]
    public int IdTipo { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("origen")]
    [StringLength(100)]
    public string? Origen { get; set; }

    [Column("ritmo")]
    [StringLength(100)]
    public string? Ritmo { get; set; }

    [Column("vestimenta")]
    [StringLength(200)]
    public string? Vestimenta { get; set; }

    [Column("descripcion")]
    [StringLength(300)]
    public string? Descripcion { get; set; }

    [Column("user_create")]
    public int UserCreate { get; set; }

    [Column("user_update")]
    public int? UserUpdate { get; set; }

    [Column("date_created", TypeName = "timestamp")]
    public DateTime? DateCreated { get; set; }

    [Column("date_update", TypeName = "timestamp")]
    public DateTime? DateUpdate { get; set; }

    [ForeignKey("IdTipo")]
    [InverseProperty("Danza")]
    public virtual DanzaTipo IdTipoNavigation { get; set; } = null!;
}