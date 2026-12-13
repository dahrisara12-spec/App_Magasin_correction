using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("Vente")]
public partial class Vente
{
    [Key]
    public int IdVente { get; set; }

    public DateTime DateVente { get; set; }

    public int? IdClient { get; set; }

    [StringLength(256)]
    public string Vendeur { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal MontantTotal { get; set; }

    [InverseProperty("IdVenteNavigation")]
    public virtual ICollection<CommandeClient> CommandeClients { get; set; } = new List<CommandeClient>();

    [InverseProperty("IdVenteNavigation")]
    public virtual Facture? Facture { get; set; }

    [ForeignKey("IdClient")]
    [InverseProperty("Ventes")]
    public virtual Client? IdClientNavigation { get; set; }

    [InverseProperty("IdVenteNavigation")]
    public virtual ICollection<LigneVente> LigneVentes { get; set; } = new List<LigneVente>();
}