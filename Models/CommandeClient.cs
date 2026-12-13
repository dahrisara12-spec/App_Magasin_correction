using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("CommandeClient")]
public partial class CommandeClient
{
    [Key]
    public int IdCommandeClient { get; set; }

    public DateTime DateCommande { get; set; }

    public int IdClient { get; set; }

    [StringLength(20)]
    public string Statut { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal MontantTotal { get; set; }

    public int? IdVente { get; set; }

    [ForeignKey("IdClient")]
    [InverseProperty("CommandeClients")]
    public virtual Client IdClientNavigation { get; set; } = null!;

    [ForeignKey("IdVente")]
    [InverseProperty("CommandeClients")]
    public virtual Vente? IdVenteNavigation { get; set; }

    [InverseProperty("IdCommandeClientNavigation")]
    public virtual ICollection<LigneCommandeClient> LigneCommandeClients { get; set; } = new List<LigneCommandeClient>();
}