using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using TaskFlow.Domain.Models;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Services
{
    /// <summary>
    /// Service d'export et d'import des données
    /// Implémente IExportService pour l'injection de dépendances
    /// </summary>
    public class ExportService : IExportService
    {
        /// <summary>
        /// Exporte les tâches au format JSON
        /// </summary>
        /// <param name="taches">Liste des tâches à exporter</param>
        /// <param name="cheminFichier">Chemin du fichier de destination</param>
        public void ExporterJSON(List<Tache> taches, string cheminFichier)
        {
            if (taches == null)
                throw new ArgumentNullException(nameof(taches));

            if (string.IsNullOrWhiteSpace(cheminFichier))
                throw new ArgumentException("Le chemin du fichier est obligatoire.", nameof(cheminFichier));

            // Options de sérialisation JSON
            var options = new JsonSerializerOptions
            {
                WriteIndented = true, // Format indenté pour lisibilité
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            // Sérialisation
            string json = JsonSerializer.Serialize(taches, options);

            // Écriture dans le fichier
            File.WriteAllText(cheminFichier, json, Encoding.UTF8);
        }

        /// <summary>
        /// Importe des tâches depuis un fichier JSON
        /// </summary>
        /// <param name="cheminFichier">Chemin du fichier source</param>
        /// <returns>Liste des tâches importées</returns>
        public List<Tache> ImporterJSON(string cheminFichier)
        {
            if (string.IsNullOrWhiteSpace(cheminFichier))
                throw new ArgumentException("Le chemin du fichier est obligatoire.", nameof(cheminFichier));

            if (!File.Exists(cheminFichier))
                throw new FileNotFoundException("Le fichier n'existe pas.", cheminFichier);

            // Lecture du fichier
            string json = File.ReadAllText(cheminFichier, Encoding.UTF8);

            // Options de désérialisation
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            // Désérialisation
            var taches = JsonSerializer.Deserialize<List<Tache>>(json, options);

            return taches ?? new List<Tache>();
        }

        /// <summary>
        /// Exporte les tâches au format CSV
        /// </summary>
        /// <param name="taches">Liste des tâches à exporter</param>
        /// <param name="cheminFichier">Chemin du fichier de destination</param>
        public void ExporterCSV(List<Tache> taches, string cheminFichier)
        {
            if (taches == null)
                throw new ArgumentNullException(nameof(taches));

            if (string.IsNullOrWhiteSpace(cheminFichier))
                throw new ArgumentException("Le chemin du fichier est obligatoire.", nameof(cheminFichier));

            using (var writer = new StreamWriter(cheminFichier, false, Encoding.UTF8))
            {
                // En-tête CSV
                writer.WriteLine("ID;Titre;Description;DateCreation;DateEcheance;Priorite;Categorie;EstTerminee;Tags");

                // Lignes de données
                foreach (var tache in taches)
                {
                    var ligne = new StringBuilder();
                    ligne.Append(tache.Id);
                    ligne.Append(';');
                    ligne.Append(EchapperCSV(tache.Titre));
                    ligne.Append(';');
                    ligne.Append(EchapperCSV(tache.Description ?? ""));
                    ligne.Append(';');
                    ligne.Append(tache.DateCreation.ToString("yyyy-MM-dd HH:mm:ss"));
                    ligne.Append(';');
                    ligne.Append(tache.DateEcheance?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
                    ligne.Append(';');
                    ligne.Append(tache.Priorite);
                    ligne.Append(';');
                    ligne.Append(tache.Categorie?.Nom ?? "");
                    ligne.Append(';');
                    ligne.Append(tache.EstTerminee ? "Oui" : "Non");
                    ligne.Append(';');
                    ligne.Append(string.Join(", ", tache.Tags.Select(t => t.Nom)));

                    writer.WriteLine(ligne.ToString());
                }
            }
        }

        /// <summary>
        /// Échappe les valeurs CSV (gère les guillemets et point-virgules)
        /// </summary>
        /// <param name="valeur">Valeur à échapper</param>
        /// <returns>Valeur échappée</returns>
        private string EchapperCSV(string valeur)
        {
            if (string.IsNullOrEmpty(valeur))
                return valeur;

            // Si la valeur contient un point-virgule, des guillemets ou un retour à la ligne
            if (valeur.Contains(';') || valeur.Contains('"') || valeur.Contains('\n'))
            {
                // Doubler les guillemets et entourer la valeur de guillemets
                return "\"" + valeur.Replace("\"", "\"\"") + "\"";
            }

            return valeur;
        }

        /// <summary>
        /// Génère un rapport textuel des tâches
        /// </summary>
        /// <param name="taches">Liste des tâches</param>
        /// <param name="cheminFichier">Chemin du fichier de destination</param>
        public void GenererRapport(List<Tache> taches, string cheminFichier)
        {
            if (taches == null)
                throw new ArgumentNullException(nameof(taches));

            if (string.IsNullOrWhiteSpace(cheminFichier))
                throw new ArgumentException("Le chemin du fichier est obligatoire.", nameof(cheminFichier));

            using (var writer = new StreamWriter(cheminFichier, false, Encoding.UTF8))
            {
                writer.WriteLine("═══════════════════════════════════════════════════════");
                writer.WriteLine("           RAPPORT TASKFLOW - " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                writer.WriteLine("═══════════════════════════════════════════════════════");
                writer.WriteLine();

                // Statistiques globales
                writer.WriteLine("📊 STATISTIQUES GLOBALES");
                writer.WriteLine("───────────────────────────────────────────────────────");
                writer.WriteLine($"Total de tâches : {taches.Count}");
                writer.WriteLine($"Terminées : {taches.Count(t => t.EstTerminee)}");
                writer.WriteLine($"En cours : {taches.Count(t => !t.EstTerminee)}");
                writer.WriteLine($"En retard : {taches.Count(t => t.EstEnRetard)}");
                writer.WriteLine();

                // Tâches par priorité
                writer.WriteLine("📈 RÉPARTITION PAR PRIORITÉ");
                writer.WriteLine("───────────────────────────────────────────────────────");
                var parPriorite = taches.GroupBy(t => t.Priorite);
                foreach (var groupe in parPriorite.OrderByDescending(g => g.Key))
                {
                    writer.WriteLine($"{groupe.Key} : {groupe.Count()} tâche(s)");
                }
                writer.WriteLine();

                // Liste détaillée des tâches
                writer.WriteLine("📋 LISTE DES TÂCHES");
                writer.WriteLine("═══════════════════════════════════════════════════════");
                foreach (var tache in taches.OrderBy(t => t.EstTerminee).ThenByDescending(t => t.Priorite))
                {
                    writer.WriteLine();
                    writer.WriteLine($"[{tache.Id}] {tache.Titre}");
                    writer.WriteLine($"Statut : {(tache.EstTerminee ? "✅ Terminée" : "⏳ En cours")}");
                    writer.WriteLine($"Priorité : {tache.Priorite}");

                    if (tache.DateEcheance.HasValue)
                    {
                        writer.WriteLine($"Échéance : {tache.DateEcheance.Value:dd/MM/yyyy}");
                        if (tache.EstEnRetard)
                            writer.WriteLine("⚠️  EN RETARD");
                    }

                    if (tache.Categorie != null)
                        writer.WriteLine($"Catégorie : {tache.Categorie.Nom}");

                    if (tache.Tags.Any())
                        writer.WriteLine($"Tags : {string.Join(", ", tache.Tags.Select(t => $"#{t.Nom}"))}");

                    if (!string.IsNullOrWhiteSpace(tache.Description))
                        writer.WriteLine($"Description : {tache.Description}");

                    writer.WriteLine("───────────────────────────────────────────────────────");
                }

                writer.WriteLine();
                writer.WriteLine("═══════════════════════════════════════════════════════");
                writer.WriteLine("                   FIN DU RAPPORT");
                writer.WriteLine("═══════════════════════════════════════════════════════");
            }
        }
    }
}
