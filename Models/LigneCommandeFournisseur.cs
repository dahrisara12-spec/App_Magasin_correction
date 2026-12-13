using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("LigneCommandeFournisseur")]
public partial class LigneCommandeFournisseur
{
    [Key]
    public int IdLigne { get; set; }

    public int IdCommande { get; set; }

    public int IdProduit { get; set; }

    public int QuantiteCommandee { get; set; }

    public int QuantiteRecue { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal PrixUnitaire { get; set; }

    [ForeignKey("IdCommande")]
    [InverseProperty("LigneCommandeFournisseurs")]
    public virtual CommandeFournisseur IdCommandeNavigation { get; set; } = null!;

    [ForeignKey("IdProduit")]
    [InverseProperty("LigneCommandeFournisseurs")]
    public virtual Produit IdProduitNavigation { get; set; } = null!;
}