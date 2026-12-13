using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("Retour")]
public partial class Retour
{
    [Key]
    public int IdRetour { get; set; }

    public int IdCommande { get; set; }

    public int IdProduit { get; set; }

    public int Quantite { get; set; }

    [StringLength(300)]
    public string Motif { get; set; } = null!;

    public DateTime DateRetour { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? MontantRembourse { get; set; }

    [StringLength(20)]
    public string Statut { get; set; } = null!;

    [ForeignKey("IdCommande")]
    [InverseProperty("Retours")]
    public virtual CommandeFournisseur IdCommandeNavigation { get; set; } = null!;

    [ForeignKey("IdProduit")]
    [InverseProperty("Retours")]
    public virtual Produit IdProduitNavigation { get; set; } = null!;
}