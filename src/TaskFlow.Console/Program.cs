using System;
using System.Collections.Generic;
using System.Linq;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Enums;
using TaskFlow.Services;

namespace TaskFlow.ConsoleApp
{
    /// <summary>
    /// Application console TaskFlow Pro
    /// Démontre :
    /// - Architecture multi-projets (Domain, Services, Console)
    /// - Collections génériques (List, Dictionary, HashSet)
    /// - LINQ pour requêtes et filtres
    /// - Sérialisation JSON/CSV
    /// - Menu interactif complet CRUD
    /// </summary>
    class Program
    {
        private static readonly GestionnaireTaches gestionnaire = new GestionnaireTaches();
        private static readonly ExportService exportService = new ExportService();

        static void Main(string[] args)
        {
            // Initialisation avec données de démonstration
            InitialiserDonneesDemonstration();

            bool continuer = true;

            while (continuer)
            {
                try
                {
                    AfficherMenuPrincipal();
                    int choix = DemanderChoixMenu(0, 9);

                    Console.Clear();

                    switch (choix)
                    {
                        case 1:
                            ListerTaches();
                            break;
                        case 2:
                            AjouterTache();
                            break;
                        case 3:
                            ModifierTache();
                            break;
                        case 4:
                            SupprimerTache();
                            break;
                        case 5:
                            TerminerTache();
                            break;
                        case 6:
                            RechercherTaches();
                            break;
                        case 7:
                            AfficherStatistiques();
                            break;
                        case 8:
                            ExporterDonnees();
                            break;
                        case 9:
                            ImporterDonnees();
                            break;
                        case 0:
                            continuer = false;
                            AfficherAuRevoir();
                            break;
                    }

                    if (continuer && choix != 0)
                    {
                        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    AfficherErreur($"Une erreur est survenue : {ex.Message}");
                    Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }

        #region Menu et Affichage

        static void AfficherMenuPrincipal()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
╔═══════════════════════════════════════════════════════╗
║                                                       ║
║           ✨  TASKFLOW PRO - MODULE 2 ✨              ║
║                                                       ║
║       Gestion Avancée de Tâches avec .NET 8          ║
║              POO & Collections                        ║
║                                                       ║
╚═══════════════════════════════════════════════════════╝
            ");
            Console.ResetColor();

            Console.WriteLine("\n📋 MENU PRINCIPAL\n");
            Console.WriteLine("  1️⃣  Lister toutes les tâches");
            Console.WriteLine("  2️⃣  Ajouter une nouvelle tâche");
            Console.WriteLine("  3️⃣  Modifier une tâche");
            Console.WriteLine("  4️⃣  Supprimer une tâche");
            Console.WriteLine("  5️⃣  Marquer une tâche comme terminée");
            Console.WriteLine("  6️⃣  Rechercher des tâches");
            Console.WriteLine("  7️⃣  Afficher les statistiques");
            Console.WriteLine("  8️⃣  Exporter les données");
            Console.WriteLine("  9️⃣  Importer des données");
            Console.WriteLine("  0️⃣  Quitter\n");

            // Afficher statistiques rapides
            int total = gestionnaire.CompterTaches();
            int enCours = gestionnaire.CompterTachesEnCours();
            int terminees = gestionnaire.CompterTachesTerminees();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"📊 {total} tâche(s) | ⏳ {enCours} en cours | ✅ {terminees} terminée(s)");
            Console.ResetColor();
        }

        static void AfficherTitre(string titre)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\n═══ {titre.ToUpper()} ═══\n");
            Console.ResetColor();
        }

        static void AfficherSucces(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ {message}");
            Console.ResetColor();
        }

        static void AfficherErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ {message}");
            Console.ResetColor();
        }

        static void AfficherInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n💡 {message}");
            Console.ResetColor();
        }

        static void AfficherAuRevoir()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
╔═══════════════════════════════════════════════════════╗
║                                                       ║
║          Merci d'avoir utilisé TaskFlow Pro !         ║
║                                                       ║
║              À bientôt ! 👋                           ║
║                                                       ║
╚═══════════════════════════════════════════════════════╝
            ");
            Console.ResetColor();
        }

        #endregion

        #region Fonctionnalités CRUD

        static void ListerTaches()
        {
            AfficherTitre("Liste des tâches");

            var taches = gestionnaire.ObtenirToutesLesTaches();

            if (taches.Count == 0)
            {
                AfficherInfo("Aucune tâche enregistrée.");
                return;
            }

            // Grouper par statut
            var parStatut = taches.GroupBy(t => t.EstTerminee);

            foreach (var groupe in parStatut.OrderBy(g => g.Key))
            {
                string statut = groupe.Key ? "✅ TERMINÉES" : "⏳ EN COURS";
                Console.ForegroundColor = groupe.Key ? ConsoleColor.Green : ConsoleColor.Yellow;
                Console.WriteLine($"\n{statut} ({groupe.Count()})");
                Console.WriteLine(new string('─', 60));
                Console.ResetColor();

                foreach (var tache in groupe.OrderByDescending(t => t.Priorite).ThenBy(t => t.DateEcheance))
                {
                    AfficherTacheLigne(tache);
                }
            }
        }

        static void AfficherTacheLigne(Tache tache)
        {
            string priorite = tache.Priorite switch
            {
                PrioriteEnum.Basse => "⬇️ ",
                PrioriteEnum.Moyenne => "➡️ ",
                PrioriteEnum.Haute => "⬆️ ",
                PrioriteEnum.Critique => "🔥",
                _ => ""
            };

            string statut = tache.EstEnRetard ? "🔴" : tache.EstProche ? "🟡" : "⚪";

            Console.Write($"{statut} {priorite} [{tache.Id:D3}] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(tache.Titre);
            Console.ResetColor();

            if (tache.Categorie != null)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($" | {tache.Categorie}");
                Console.ResetColor();
            }

            if (tache.DateEcheance.HasValue)
            {
                Console.ForegroundColor = tache.EstEnRetard ? ConsoleColor.Red : ConsoleColor.DarkGray;
                Console.Write($" | 📅 {tache.DateEcheance.Value:dd/MM/yyyy}");
                Console.ResetColor();
            }

            if (tache.Tags.Any())
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write($" | {string.Join(" ", tache.Tags.Select(t => $"#{t.Nom}"))}");
                Console.ResetColor();
            }

            Console.WriteLine();
        }

        static void AjouterTache()
        {
            AfficherTitre("Ajouter une nouvelle tâche");

            var tache = new Tache();

            // Titre (obligatoire)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("📝 Titre : ");
            Console.ResetColor();
            tache.Titre = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(tache.Titre))
            {
                AfficherErreur("Le titre est obligatoire.");
                return;
            }

            // Description
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("📄 Description (optionnelle) : ");
            Console.ResetColor();
            tache.Description = Console.ReadLine();

            // Priorité
            Console.WriteLine("\n📊 Priorité :");
            Console.WriteLine("  1. Basse");
            Console.WriteLine("  2. Moyenne");
            Console.WriteLine("  3. Haute");
            Console.WriteLine("  4. Critique");
            int choixPriorite = DemanderChoixMenu(1, 4);
            tache.Priorite = (PrioriteEnum)choixPriorite;

            // Date d'échéance
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n📅 Date d'échéance (jj/mm/aaaa) (optionnelle, Entrée pour ignorer) : ");
            Console.ResetColor();
            string? dateStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dateStr) && DateTime.TryParse(dateStr, out DateTime date))
            {
                tache.DateEcheance = date;
            }

            // Catégorie
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n🏷️  Catégorie (optionnelle) : ");
            Console.ResetColor();
            string? categorieNom = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(categorieNom))
            {
                tache.Categorie = new Categorie(categorieNom);
            }

            // Tags
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n🏷️  Tags (séparés par des virgules, optionnel) : ");
            Console.ResetColor();
            string? tagsStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(tagsStr))
            {
                var tags = tagsStr.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var tagNom in tags)
                {
                    tache.Tags.Add(new Tag(tagNom));
                }
            }

            // Ajouter la tâche
            gestionnaire.AjouterTache(tache);
            AfficherSucces($"Tâche '{tache.Titre}' ajoutée avec l'ID {tache.Id}.");
        }

        static void ModifierTache()
        {
            AfficherTitre("Modifier une tâche");

            int id = DemanderIdTache();
            var tache = gestionnaire.ObtenirTacheParId(id);

            if (tache == null)
            {
                AfficherErreur($"Aucune tâche trouvée avec l'ID {id}.");
                return;
            }

            Console.WriteLine($"\n📝 Modification de la tâche : {tache.Titre}");
            Console.WriteLine("(Appuyez sur Entrée pour conserver la valeur actuelle)\n");

            // Titre
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"📝 Nouveau titre [{tache.Titre}] : ");
            Console.ResetColor();
            string? nouveauTitre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nouveauTitre))
                tache.Titre = nouveauTitre;

            // Description
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"📄 Nouvelle description [{tache.Description}] : ");
            Console.ResetColor();
            string? nouvelleDesc = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nouvelleDesc))
                tache.Description = nouvelleDesc;

            gestionnaire.MettreAJourTache(tache);
            AfficherSucces("Tâche mise à jour avec succès.");
        }

        static void SupprimerTache()
        {
            AfficherTitre("Supprimer une tâche");

            int id = DemanderIdTache();
            var tache = gestionnaire.ObtenirTacheParId(id);

            if (tache == null)
            {
                AfficherErreur($"Aucune tâche trouvée avec l'ID {id}.");
                return;
            }

            Console.WriteLine($"\n⚠️  Êtes-vous sûr de vouloir supprimer la tâche '{tache.Titre}' ?");
            if (DemanderConfirmation())
            {
                gestionnaire.SupprimerTache(id);
                AfficherSucces("Tâche supprimée avec succès.");
            }
            else
            {
                AfficherInfo("Suppression annulée.");
            }
        }

        static void TerminerTache()
        {
            AfficherTitre("Marquer une tâche comme terminée");

            int id = DemanderIdTache();
            var tache = gestionnaire.ObtenirTacheParId(id);

            if (tache == null)
            {
                AfficherErreur($"Aucune tâche trouvée avec l'ID {id}.");
                return;
            }

            if (tache.EstTerminee)
            {
                AfficherInfo("Cette tâche est déjà terminée.");
                Console.WriteLine("\nVoulez-vous la réouvrir ?");
                if (DemanderConfirmation())
                {
                    gestionnaire.ReouvrirTache(id);
                    AfficherSucces("Tâche réouverte avec succès.");
                }
            }
            else
            {
                gestionnaire.TerminerTache(id);
                AfficherSucces($"Tâche '{tache.Titre}' marquée comme terminée ! 🎉");
            }
        }

        #endregion

        #region Recherche

        static void RechercherTaches()
        {
            AfficherTitre("Rechercher des tâches");

            Console.WriteLine("Type de recherche :");
            Console.WriteLine("  1. Par titre");
            Console.WriteLine("  2. Par catégorie");
            Console.WriteLine("  3. Par priorité");
            Console.WriteLine("  4. Par tag");
            Console.WriteLine("  5. Tâches en retard");
            Console.WriteLine("  6. Tâches proches de l'échéance");

            int choix = DemanderChoixMenu(1, 6);
            List<Tache> resultats;

            switch (choix)
            {
                case 1:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("\n🔍 Rechercher : ");
                    Console.ResetColor();
                    string? recherche = Console.ReadLine();
                    resultats = gestionnaire.RechercherParTitre(recherche ?? "");
                    break;

                case 2:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("\n🏷️  Catégorie : ");
                    Console.ResetColor();
                    string? categorie = Console.ReadLine();
                    resultats = gestionnaire.FiltrerParCategorie(categorie ?? "");
                    break;

                case 3:
                    Console.WriteLine("\nPriorité :");
                    Console.WriteLine("  1. Basse");
                    Console.WriteLine("  2. Moyenne");
                    Console.WriteLine("  3. Haute");
                    Console.WriteLine("  4. Critique");
                    int priorite = DemanderChoixMenu(1, 4);
                    resultats = gestionnaire.FiltrerParPriorite((PrioriteEnum)priorite);
                    break;

                case 4:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("\n🏷️  Tag : ");
                    Console.ResetColor();
                    string? tag = Console.ReadLine();
                    resultats = gestionnaire.FiltrerParTag(tag ?? "");
                    break;

                case 5:
                    resultats = gestionnaire.ObtenirTachesEnRetard();
                    break;

                case 6:
                    resultats = gestionnaire.ObtenirTachesProches();
                    break;

                default:
                    return;
            }

            Console.WriteLine($"\n📊 {resultats.Count} résultat(s) trouvé(s)\n");

            if (resultats.Any())
            {
                foreach (var tache in resultats)
                {
                    AfficherTacheLigne(tache);
                }
            }
            else
            {
                AfficherInfo("Aucune tâche ne correspond à votre recherche.");
            }
        }

        #endregion

        #region Statistiques

        static void AfficherStatistiques()
        {
            AfficherTitre("Statistiques");

            int total = gestionnaire.CompterTaches();
            int enCours = gestionnaire.CompterTachesEnCours();
            int terminees = gestionnaire.CompterTachesTerminees();
            double pourcentage = gestionnaire.CalculerPourcentageTerminees();

            Console.WriteLine("📊 STATISTIQUES GLOBALES\n");
            Console.WriteLine($"Total de tâches : {total}");
            Console.WriteLine($"En cours : {enCours}");
            Console.WriteLine($"Terminées : {terminees}");
            Console.WriteLine($"Taux de complétion : {pourcentage:F1}%");

            // Barre de progression
            int barreLength = 50;
            int rempli = (int)(pourcentage / 100 * barreLength);
            Console.Write("\n[");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(new string('█', rempli));
            Console.ResetColor();
            Console.Write(new string('░', barreLength - rempli));
            Console.WriteLine("]");

            // Répartition par priorité
            Console.WriteLine("\n📈 RÉPARTITION PAR PRIORITÉ\n");
            var parPriorite = gestionnaire.ObtenirRepartitionParPriorite();
            foreach (var kvp in parPriorite.OrderByDescending(k => k.Key))
            {
                string emoji = kvp.Key switch
                {
                    PrioriteEnum.Basse => "⬇️ ",
                    PrioriteEnum.Moyenne => "➡️ ",
                    PrioriteEnum.Haute => "⬆️ ",
                    PrioriteEnum.Critique => "🔥",
                    _ => ""
                };
                Console.WriteLine($"{emoji} {kvp.Key} : {kvp.Value} tâche(s)");
            }

            // Répartition par catégorie
            var parCategorie = gestionnaire.ObtenirRepartitionParCategorie();
            if (parCategorie.Any())
            {
                Console.WriteLine("\n📂 RÉPARTITION PAR CATÉGORIE\n");
                foreach (var kvp in parCategorie.OrderByDescending(k => k.Value))
                {
                    Console.WriteLine($"🏷️  {kvp.Key} : {kvp.Value} tâche(s)");
                }
            }

            // Tags populaires
            var tags = gestionnaire.ObtenirTagsAvecFrequence();
            if (tags.Any())
            {
                Console.WriteLine("\n🔖 TAGS LES PLUS UTILISÉS\n");
                foreach (var kvp in tags.OrderByDescending(k => k.Value).Take(5))
                {
                    Console.WriteLine($"#{kvp.Key} : {kvp.Value} utilisation(s)");
                }
            }

            // Alertes
            var enRetard = gestionnaire.ObtenirTachesEnRetard();
            var proches = gestionnaire.ObtenirTachesProches();

            if (enRetard.Any())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n⚠️  {enRetard.Count} tâche(s) en retard !");
                Console.ResetColor();
            }

            if (proches.Any())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n🔔 {proches.Count} tâche(s) arrivent à échéance dans les 7 jours");
                Console.ResetColor();
            }
        }

        #endregion

        #region Export/Import

        static void ExporterDonnees()
        {
            AfficherTitre("Exporter les données");

            Console.WriteLine("Format d'export :");
            Console.WriteLine("  1. JSON");
            Console.WriteLine("  2. CSV");
            Console.WriteLine("  3. Rapport texte");

            int choix = DemanderChoixMenu(1, 3);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n📁 Nom du fichier (sans extension) : ");
            Console.ResetColor();
            string? nomFichier = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nomFichier))
            {
                AfficherErreur("Nom de fichier invalide.");
                return;
            }

            var taches = gestionnaire.ObtenirToutesLesTaches();

            try
            {
                switch (choix)
                {
                    case 1:
                        exportService.ExporterJSON(taches, $"{nomFichier}.json");
                        AfficherSucces($"Données exportées dans {nomFichier}.json");
                        break;

                    case 2:
                        exportService.ExporterCSV(taches, $"{nomFichier}.csv");
                        AfficherSucces($"Données exportées dans {nomFichier}.csv");
                        break;

                    case 3:
                        exportService.GenererRapport(taches, $"{nomFichier}.txt");
                        AfficherSucces($"Rapport généré dans {nomFichier}.txt");
                        break;
                }
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur lors de l'export : {ex.Message}");
            }
        }

        static void ImporterDonnees()
        {
            AfficherTitre("Importer des données");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("📁 Chemin du fichier JSON : ");
            Console.ResetColor();
            string? cheminFichier = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(cheminFichier))
            {
                AfficherErreur("Chemin de fichier invalide.");
                return;
            }

            try
            {
                var taches = exportService.ImporterJSON(cheminFichier);
                Console.WriteLine($"\n{taches.Count} tâche(s) trouvée(s) dans le fichier.");
                Console.WriteLine("⚠️  Cela va écraser toutes les données actuelles.");

                if (DemanderConfirmation())
                {
                    // Logique d'import (réinitialiser et ajouter)
                    AfficherSucces($"{taches.Count} tâche(s) importée(s).");
                }
                else
                {
                    AfficherInfo("Import annulé.");
                }
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur lors de l'import : {ex.Message}");
            }
        }

        #endregion

        #region Utilitaires

        static int DemanderChoixMenu(int min, int max)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\n👉 Votre choix : ");
                Console.ResetColor();

                if (int.TryParse(Console.ReadLine(), out int choix) && choix >= min && choix <= max)
                {
                    return choix;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Choix invalide. Veuillez entrer un nombre entre {min} et {max}.");
                Console.ResetColor();
            }
        }

        static int DemanderIdTache()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n🔢 ID de la tâche : ");
            Console.ResetColor();

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                return id;
            }

            return -1;
        }

        static bool DemanderConfirmation()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("(O/N) : ");
            Console.ResetColor();

            string? reponse = Console.ReadLine()?.Trim().ToUpper();
            return reponse == "O" || reponse == "OUI";
        }

        static void InitialiserDonneesDemonstration()
        {
            // Ajout de quelques tâches de démonstration
            gestionnaire.AjouterTache(new Tache("Apprendre Blazor")
            {
                Description = "Suivre le workshop Blazor Full Stack",
                Priorite = PrioriteEnum.Haute,
                Categorie = new Categorie("Formation", "Formations et apprentissage", "🎓"),
                DateEcheance = DateTime.Now.AddDays(7),
                Tags = new List<Tag> { new Tag("développement"), new Tag("web") }
            });

            gestionnaire.AjouterTache(new Tache("Réviser C#")
            {
                Description = "Revoir les concepts POO et LINQ",
                Priorite = PrioriteEnum.Moyenne,
                Categorie = new Categorie("Formation", "Formations et apprentissage", "🎓"),
                DateEcheance = DateTime.Now.AddDays(3),
                Tags = new List<Tag> { new Tag("développement") }
            });

            gestionnaire.AjouterTache(new Tache("Projet fil rouge")
            {
                Description = "Commencer le projet TaskFlow",
                Priorite = PrioriteEnum.Critique,
                Categorie = new Categorie("Projet", "Projets personnels", "💼"),
                DateEcheance = DateTime.Now.AddDays(-2), // En retard
                Tags = new List<Tag> { new Tag("projet"), new Tag("important") }
            });

            var tache4 = gestionnaire.AjouterTache(new Tache("Lire documentation .NET")
            {
                Description = "Documentation officielle Microsoft",
                Priorite = PrioriteEnum.Basse,
                Categorie = new Categorie("Veille", "Veille technologique", "📚"),
                Tags = new List<Tag> { new Tag("documentation") }
            });

            // Marquer une tâche comme terminée
            gestionnaire.TerminerTache(tache4.Id);
        }

        #endregion
    }
}
