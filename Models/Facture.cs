using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("Facture")]
[Index("NumeroFacture", Name = "UQ_Facture_Numero", IsUnique = true)]
[Index("IdVente", Name = "UQ_Facture_Vente", IsUnique = true)]
public partial class Facture
{
    [Key]
    public int IdFacture { get; set; }

    [StringLength(20)]
    public string NumeroFacture { get; set; } = null!;

    public DateTime DateFacture { get; set; }

    public int IdVente { get; set; }

    [Column("MontantHT", TypeName = "decimal(10, 2)")]
    public decimal MontantHT { get; set; }

    [Column("TVA", TypeName = "decimal(10, 2)")]
    public decimal TVA { get; set; }

    [Column("MontantTTC", TypeName = "decimal(10, 2)")]
    public decimal MontantTTC { get; set; }

    [ForeignKey("IdVente")]
    [InverseProperty("Facture")]
    public virtual Vente IdVenteNavigation { get; set; } = null!;
}