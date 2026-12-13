using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace App_Magasin.Models;

// Contexte métier (Database First) : même contenu que ce que génère
// Scaffold-DbContext depuis BD_Magasin. On peut le régénérer à tout moment
// avec la commande du guide (-Force écrase ce fichier et les classes du dossier Models).
public partial class MagasinContext : DbContext
{
    public MagasinContext()
    {
    }

    public MagasinContext(DbContextOptions<MagasinContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categorie> Categories { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<CommandeClient> CommandeClients { get; set; }

    public virtual DbSet<CommandeFournisseur> CommandeFournisseurs { get; set; }

    public virtual DbSet<Facture> Factures { get; set; }

    public virtual DbSet<Fournisseur> Fournisseurs { get; set; }

    public virtual DbSet<LigneCommandeClient> LigneCommandeClients { get; set; }

    public virtual DbSet<LigneCommandeFournisseur> LigneCommandeFournisseurs { get; set; }

    public virtual DbSet<LigneVente> LigneVentes { get; set; }

    public virtual DbSet<Produit> Produits { get; set; }

    public virtual DbSet<Reception> Receptions { get; set; }

    public virtual DbSet<Retour> Retours { get; set; }

    public virtual DbSet<Vente> Ventes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categorie>(entity =>
        {
            entity.HasKey(e => e.IdCategorie).HasName("PK_Categorie");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.IdClient).HasName("PK_Client");
        });

        modelBuilder.Entity<CommandeClient>(entity =>
        {
            entity.HasKey(e => e.IdCommandeClient).HasName("PK_CommandeClient");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.CommandeClients)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CommandeClient_Client");

            entity.HasOne(d => d.IdVenteNavigation).WithMany(p => p.CommandeClients)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_CommandeClient_Vente");
        });

        modelBuilder.Entity<CommandeFournisseur>(entity =>
        {
            entity.HasKey(e => e.IdCommande).HasName("PK_CommandeFournisseur");

            entity.HasOne(d => d.IdFournisseurNavigation).WithMany(p => p.CommandeFournisseurs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CommandeFournisseur_Fournisseur");
        });

        modelBuilder.Entity<Facture>(entity =>
        {
            entity.HasKey(e => e.IdFacture).HasName("PK_Facture");

            entity.HasOne(d => d.IdVenteNavigation).WithOne(p => p.Facture)
                .HasForeignKey<Facture>(d => d.IdVente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Facture_Vente");
        });

        modelBuilder.Entity<Fournisseur>(entity =>
        {
            entity.HasKey(e => e.IdFournisseur).HasName("PK_Fournisseur");
        });

        modelBuilder.Entity<LigneCommandeClient>(entity =>
        {
            entity.HasKey(e => e.IdLigne).HasName("PK_LigneCommandeClient");

            entity.HasOne(d => d.IdCommandeClientNavigation).WithMany(p => p.LigneCommandeClients)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_LigneCommandeClient_Commande");

            entity.HasOne(d => d.IdProduitNavigation).WithMany(p => p.LigneCommandeClients)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LigneCommandeClient_Produit");
        });

        modelBuilder.Entity<LigneCommandeFournisseur>(entity =>
        {
            entity.HasKey(e => e.IdLigne).HasName("PK_LigneCommandeFournisseur");

            entity.HasOne(d => d.IdCommandeNavigation).WithMany(p => p.LigneCommandeFournisseurs)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_LigneCommandeFournisseur_Commande");

            entity.HasOne(d => d.IdProduitNavigation).WithMany(p => p.LigneCommandeFournisseurs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LigneCommandeFournisseur_Produit");
        });

        modelBuilder.Entity<LigneVente>(entity =>
        {
            entity.HasKey(e => e.IdLigne).HasName("PK_LigneVente");

            entity.HasOne(d => d.IdProduitNavigation).WithMany(p => p.LigneVentes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LigneVente_Produit");

            entity.HasOne(d => d.IdVenteNavigation).WithMany(p => p.LigneVentes)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_LigneVente_Vente");
        });

        modelBuilder.Entity<Produit>(entity =>
        {
            entity.HasKey(e => e.IdProduit).HasName("PK_Produit");

            entity.HasOne(d => d.IdCategorieNavigation).WithMany(p => p.Produits)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Produit_Categorie");
        });

        modelBuilder.Entity<Reception>(entity =>
        {
            entity.HasKey(e => e.IdReception).HasName("PK_Reception");

            entity.HasOne(d => d.IdCommandeNavigation).WithMany(p => p.Receptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reception_Commande");
        });

        modelBuilder.Entity<Retour>(entity =>
        {
            entity.HasKey(e => e.IdRetour).HasName("PK_Retour");

            entity.HasOne(d => d.IdCommandeNavigation).WithMany(p => p.Retours)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Retour_Commande");

            entity.HasOne(d => d.IdProduitNavigation).WithMany(p => p.Retours)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Retour_Produit");
        });

        modelBuilder.Entity<Vente>(entity =>
        {
            entity.HasKey(e => e.IdVente).HasName("PK_Vente");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Ventes)
                .HasConstraintName("FK_Vente_Client");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
