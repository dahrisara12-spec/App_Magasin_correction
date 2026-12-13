using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("Fournisseur")]
public partial class Fournisseur
{
    [Key]
    public int IdFournisseur { get; set; }

    [StringLength(100)]
    public string Nom { get; set; } = null!;

    [StringLength(20)]
    public string? Telephone { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? Adresse { get; set; }

    [InverseProperty("IdFournisseurNavigation")]
    public virtual ICollection<CommandeFournisseur> CommandeFournisseurs { get; set; } = new List<CommandeFournisseur>();
}