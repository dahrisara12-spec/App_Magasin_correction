using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

[Table("Reception")]
public partial class Reception
{
    [Key]
    public int IdReception { get; set; }

    public int IdCommande { get; set; }

    public DateTime DateReception { get; set; }

    [StringLength(300)]
    public string? Remarque { get; set; }

    [ForeignKey("IdCommande")]
    [InverseProperty("Receptions")]
    public virtual CommandeFournisseur IdCommandeNavigation { get; set; } = null!;
}