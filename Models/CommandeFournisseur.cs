using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("CommandeFournisseur")]
public partial class CommandeFournisseur
{
    [Key]
    public int IdCommande { get; set; }

    public DateTime DateCommande { get; set; }

    public int IdFournisseur { get; set; }

    [StringLength(20)]
    public string Statut { get; set; } = null!;

    [ForeignKey("IdFournisseur")]
    [InverseProperty("CommandeFournisseurs")]
    public virtual Fournisseur IdFournisseurNavigation { get; set; } = null!;

    [InverseProperty("IdCommandeNavigation")]
    public virtual ICollection<LigneCommandeFournisseur> LigneCommandeFournisseurs { get; set; } = new List<LigneCommandeFournisseur>();

    [InverseProperty("IdCommandeNavigation")]
    public virtual ICollection<Reception> Receptions { get; set; } = new List<Reception>();

    [InverseProperty("IdCommandeNavigation")]
    public virtual ICollection<Retour> Retours { get; set; } = new List<Retour>();
}