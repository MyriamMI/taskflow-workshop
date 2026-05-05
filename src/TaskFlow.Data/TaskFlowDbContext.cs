using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Entities;

namespace TaskFlow.Data;

public class TaskFlowDbContext : DbContext
{
    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : base(options) { }

    public DbSet<Tache> Taches => Set<Tache>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tache>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Titre).IsRequired().HasMaxLength(100);
            entity.Property(t => t.Description).HasMaxLength(500);
            entity.Property(t => t.Priorite).IsRequired().HasMaxLength(20);
            entity.Property(t => t.Statut).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Tache>().HasData(
            new Tache { Id = 1, Titre = "Configurer le projet", Priorite = "Haute", Statut = "Terminee", DateCreation = new DateTime(2025, 1, 1) },
            new Tache { Id = 2, Titre = "Creer les composants", Priorite = "Critique", Statut = "En cours", DateCreation = new DateTime(2025, 1, 2) },
            new Tache { Id = 3, Titre = "Ecrire les tests", Priorite = "Moyenne", Statut = "A faire", DateCreation = new DateTime(2025, 1, 3) }
        );
    }
}