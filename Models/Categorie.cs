using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("Categorie")]
[Index("Libelle", Name = "UQ_Categorie_Libelle", IsUnique = true)]
public partial class Categorie
{
    [Key]
    public int IdCategorie { get; set; }

    [StringLength(50)]
    public string Libelle { get; set; } = null!;

    [InverseProperty("IdCategorieNavigation")]
    public virtual ICollection<Produit> Produits { get; set; } = new List<Produit>();
}