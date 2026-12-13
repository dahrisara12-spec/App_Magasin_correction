using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("Produit")]
[Index("Code", Name = "UQ_Produit_Code", IsUnique = true)]
public partial class Produit
{
    [Key]
    public int IdProduit { get; set; }

    [StringLength(20)]
    public string Code { get; set; } = null!;

    [StringLength(100)]
    public string Nom { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal PrixAchat { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal PrixVente { get; set; }

    public int Quantite { get; set; }

    public int SeuilAlerte { get; set; }

    public int IdCategorie { get; set; }

    [ForeignKey("IdCategorie")]
    [InverseProperty("Produits")]
    public virtual Categorie IdCategorieNavigation { get; set; } = null!;

    [InverseProperty("IdProduitNavigation")]
    public virtual ICollection<LigneCommandeClient> LigneCommandeClients { get; set; } = new List<LigneCommandeClient>();

    [InverseProperty("IdProduitNavigation")]
    public virtual ICollection<LigneCommandeFournisseur> LigneCommandeFournisseurs { get; set; } = new List<LigneCommandeFournisseur>();

    [InverseProperty("IdProduitNavigation")]
    public virtual ICollection<LigneVente> LigneVentes { get; set; } = new List<LigneVente>();

    [InverseProperty("IdProduitNavigation")]
    public virtual ICollection<Retour> Retours { get; set; } = new List<Retour>();
}