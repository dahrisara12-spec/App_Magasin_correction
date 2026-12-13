using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("LigneVente")]
public partial class LigneVente
{
    [Key]
    public int IdLigne { get; set; }

    public int IdVente { get; set; }

    public int IdProduit { get; set; }

    public int Quantite { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal PrixUnitaire { get; set; }

    [ForeignKey("IdProduit")]
    [InverseProperty("LigneVentes")]
    public virtual Produit IdProduitNavigation { get; set; } = null!;

    [ForeignKey("IdVente")]
    [InverseProperty("LigneVentes")]
    public virtual Vente IdVenteNavigation { get; set; } = null!;
}