using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("Client")]
public partial class Client
{
    [Key]
    public int IdClient { get; set; }

    [StringLength(50)]
    public string Nom { get; set; } = null!;

    [StringLength(50)]
    public string Prenom { get; set; } = null!;

    [StringLength(20)]
    public string? Telephone { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? Adresse { get; set; }

    [InverseProperty("IdClientNavigation")]
    public virtual ICollection<CommandeClient> CommandeClients { get; set; } = new List<CommandeClient>();

    [InverseProperty("IdClientNavigation")]
    public virtual ICollection<Vente> Ventes { get; set; } = new List<Vente>();
}