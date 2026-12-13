using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("LigneCommandeClient")]
public partial class LigneCommandeClient
{
    [Key]
    public int IdLigne { get; set; }

    public int IdCommandeClient { get; set; }

    public int IdProduit { get; set; }

    public int Quantite { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal PrixUnitaire { get; set; }

    [ForeignKey("IdCommandeClient")]
    [InverseProperty("LigneCommandeClients")]
    public virtual CommandeClient IdCommandeClientNavigation { get; set; } = null!;

    [ForeignKey("IdProduit")]
    [InverseProperty("LigneCommandeClients")]
    public virtual Produit IdProduitNavigation { get; set; } = null!;
}