using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Data
{
    /// <summary>
    /// Contexte de base de donnees Entity Framework Core pour TaskFlow
    /// Represente la connexion a la base SQLite et definit les tables
    /// </summary>
    public class TaskFlowDbContext : DbContext
    {
        /// <summary>
        /// Table des taches
        /// </summary>
        public DbSet<Tache> Taches => Set<Tache>();

        /// <summary>
        /// Table des categories
        /// </summary>
        public DbSet<Categorie> Categories => Set<Categorie>();

        /// <summary>
        /// Table des tags
        /// </summary>
        public DbSet<Tag> Tags => Set<Tag>();

        /// <summary>
        /// Table des utilisateurs
        /// </summary>
        public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();

        public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Configuration du modele de donnees (Fluent API)
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration de la table Tache
            modelBuilder.Entity<Tache>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Titre).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Description).HasMaxLength(500);
                entity.Property(t => t.Notes).HasMaxLength(1000);
                entity.Property(t => t.Priorite).HasConversion<string>();

                // Relation Tache -> Categorie (many-to-one)
                entity.HasOne(t => t.Categorie)
                      .WithMany()
                      .HasForeignKey("CategorieId")
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);

                // Relation Tache -> Utilisateur (many-to-one)
                entity.HasOne(t => t.Utilisateur)
                      .WithMany()
                      .HasForeignKey("UtilisateurId")
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);

                // Relation Tache -> Tags (many-to-many)
                entity.HasMany(t => t.Tags)
                      .WithMany();

                // Ignorer les proprietes calculees
                entity.Ignore(t => t.EstEnRetard);
                entity.Ignore(t => t.EstProche);
                entity.Ignore(t => t.JoursRestants);
                entity.Ignore(t => t.DureeExecution);
            });

            // Configuration de la table Categorie
            modelBuilder.Entity<Categorie>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nom).IsRequired().HasMaxLength(50);
            });

            // Configuration de la table Tag
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Nom).IsRequired().HasMaxLength(30);
                entity.Ignore(t => t.NomNormalise);
            });

            // Configuration de la table Utilisateur
            modelBuilder.Entity<Utilisateur>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.NomUtilisateur).IsRequired().HasMaxLength(50);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.Ignore(u => u.NomComplet);
                entity.Ignore(u => u.Initiales);
            });

            // Donnees initiales (Seed Data)
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Donnees de demonstration inserees automatiquement
        /// </summary>
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Categories
            modelBuilder.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nom = "Formation", Description = "Formations et apprentissage", Icone = "F" },
                new Categorie { Id = 2, Nom = "Projet", Description = "Projets personnels", Icone = "P" },
                new Categorie { Id = 3, Nom = "Veille", Description = "Veille technologique", Icone = "V" },
                new Categorie { Id = 4, Nom = "Personnel", Description = "Taches personnelles", Icone = "H" }
            );

            // Taches de demonstration
            modelBuilder.Entity<Tache>(entity =>
            {
                entity.HasData(
                    new
                    {
                        Id = 1,
                        Titre = "Apprendre Blazor",
                        Description = "Suivre le workshop Blazor Full Stack",
                        Priorite = PrioriteEnum.Haute,
                        CategorieId = 1,
                        DateCreation = new DateTime(2024, 1, 15),
                        DateEcheance = (DateTime?)DateTime.Now.AddDays(7),
                        EstTerminee = false
                    },
                    new
                    {
                        Id = 2,
                        Titre = "Reviser C#",
                        Description = "Revoir les concepts POO et LINQ",
                        Priorite = PrioriteEnum.Moyenne,
                        CategorieId = 1,
                        DateCreation = new DateTime(2024, 1, 15),
                        DateEcheance = (DateTime?)DateTime.Now.AddDays(3),
                        EstTerminee = false
                    },
                    new
                    {
                        Id = 3,
                        Titre = "Projet fil rouge",
                        Description = "Commencer le projet TaskFlow",
                        Priorite = PrioriteEnum.Critique,
                        CategorieId = 2,
                        DateCreation = new DateTime(2024, 1, 10),
                        DateEcheance = (DateTime?)DateTime.Now.AddDays(-2),
                        EstTerminee = false
                    },
                    new
                    {
                        Id = 4,
                        Titre = "Lire documentation .NET",
                        Description = "Documentation officielle Microsoft",
                        Priorite = PrioriteEnum.Basse,
                        CategorieId = 3,
                        DateCreation = new DateTime(2024, 1, 12),
                        EstTerminee = true,
                        DateCompletion = (DateTime?)new DateTime(2024, 1, 14)
                    }
                );
            });
        }
    }
}
