using System;
using Calculatrice.Models;
using Calculatrice.Services;

namespace Calculatrice
{
    /// <summary>
    /// Application de calcul de temps et durées
    /// Démontre :
    /// - Manipulation des types DateTime et TimeSpan
    /// - Menu interactif avec switch/case
    /// - Calculs sur les dates et heures
    /// - Formatage de résultats
    /// </summary>
    class Program
    {
        private static readonly DureeCalculator calculator = new DureeCalculator();

        static void Main(string[] args)
        {
            bool continuer = true;

            while (continuer)
            {
                try
                {
                    MenuService.AfficherMenuPrincipal();

                    int choix = ValidationService.DemanderChoixMenu(0, 6);

                    // Structure switch pour gérer les choix
                    switch (choix)
                    {
                        case 1:
                            AdditionnerDurees();
                            break;

                        case 2:
                            SoustraireDurees();
                            break;

                        case 3:
                            CalculerDureeEntreDates();
                            break;

                        case 4:
                            CalculerJoursOuvrables();
                            break;

                        case 5:
                            CalculerTempsRestant();
                            break;

                        case 6:
                            AjouterDureeADate();
                            break;

                        case 0:
                            continuer = false;
                            MenuService.AfficherAuRevoir();
                            break;

                        default:
                            MenuService.AfficherErreur("Choix invalide.");
                            break;
                    }

                    if (continuer && choix != 0)
                    {
                        MenuService.AttendreUtilisateur();
                    }
                }
                catch (Exception ex)
                {
                    MenuService.AfficherErreur($"Une erreur est survenue : {ex.Message}");
                    MenuService.AttendreUtilisateur();
                }
            }
        }

        /// <summary>
        /// Additionne deux durées saisies par l'utilisateur
        /// </summary>
        static void AdditionnerDurees()
        {
            MenuService.AfficherTitreSection("Addition de durées");

            TimeSpan duree1 = ValidationService.DemanderDuree("Première durée");
            TimeSpan duree2 = ValidationService.DemanderDuree("Deuxième durée");

            TimeSpan resultat = calculator.Additionner(duree1, duree2);

            MenuService.AfficherResultat(
                $"{calculator.FormaterDuree(duree1)} + {calculator.FormaterDuree(duree2)}",
                calculator.FormaterDuree(resultat)
            );

            // Affichage additionnel en format détaillé
            var (jours, heures, minutes) = calculator.ConvertirEnDHM(resultat);
            MenuService.AfficherInfo($"Soit : {jours} jour(s), {heures} heure(s), {minutes} minute(s)");
        }

        /// <summary>
        /// Soustrait deux durées saisies par l'utilisateur
        /// </summary>
        static void SoustraireDurees()
        {
            MenuService.AfficherTitreSection("Soustraction de durées");

            TimeSpan duree1 = ValidationService.DemanderDuree("Première durée (base)");
            TimeSpan duree2 = ValidationService.DemanderDuree("Deuxième durée (à soustraire)");

            TimeSpan resultat = calculator.Soustraire(duree1, duree2);

            MenuService.AfficherResultat(
                $"{calculator.FormaterDuree(duree1)} - {calculator.FormaterDuree(duree2)}",
                calculator.FormaterDuree(resultat)
            );
        }

        /// <summary>
        /// Calcule la durée entre deux dates
        /// </summary>
        static void CalculerDureeEntreDates()
        {
            MenuService.AfficherTitreSection("Durée entre deux dates");

            DateTime dateDebut = ValidationService.DemanderDateHeure("📅 DATE DE DÉBUT");
            DateTime dateFin = ValidationService.DemanderDateHeure("📅 DATE DE FIN");

            if (dateFin < dateDebut)
            {
                MenuService.AfficherErreur("La date de fin doit être postérieure à la date de début.");
                return;
            }

            TimeSpan duree = calculator.CalculerDureeEntreDates(dateDebut, dateFin);

            MenuService.AfficherResultat("Durée totale", calculator.FormaterDuree(duree));

            // Détails supplémentaires
            var (jours, heures, minutes) = calculator.ConvertirEnDHM(duree);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n📊 Détails :");
            Console.WriteLine($"   • Jours : {jours}");
            Console.WriteLine($"   • Heures : {(int)duree.TotalHours}");
            Console.WriteLine($"   • Minutes : {(int)duree.TotalMinutes}");
            Console.WriteLine($"   • Secondes : {(int)duree.TotalSeconds}");
            Console.ResetColor();
        }

        /// <summary>
        /// Calcule le nombre de jours ouvrables entre deux dates
        /// </summary>
        static void CalculerJoursOuvrables()
        {
            MenuService.AfficherTitreSection("Jours ouvrables entre deux dates");

            DateTime dateDebut = ValidationService.DemanderDate("📅 Date de début");
            DateTime dateFin = ValidationService.DemanderDate("📅 Date de fin");

            if (dateFin < dateDebut)
            {
                MenuService.AfficherErreur("La date de fin doit être postérieure à la date de début.");
                return;
            }

            int joursOuvrables = calculator.CalculerJoursOuvrables(dateDebut, dateFin);
            TimeSpan dureeTotal = dateFin - dateDebut;
            int joursTotaux = (int)dureeTotal.TotalDays + 1; // +1 pour inclure le dernier jour

            MenuService.AfficherResultat("Jours ouvrables (lun-ven)", joursOuvrables.ToString());
            MenuService.AfficherInfo($"Sur un total de {joursTotaux} jour(s) calendrier");
        }

        /// <summary>
        /// Calcule le temps restant jusqu'à une date future
        /// </summary>
        static void CalculerTempsRestant()
        {
            MenuService.AfficherTitreSection("Temps restant jusqu'à une date");

            DateTime dateCible = ValidationService.DemanderDateHeure("📅 DATE CIBLE");
            TimeSpan tempsRestant = calculator.CalculerTempsRestant(dateCible);

            if (tempsRestant.TotalSeconds < 0)
            {
                MenuService.AfficherInfo("⚠️  Cette date est dans le passé !");
                MenuService.AfficherResultat("Temps écoulé depuis", calculator.FormaterDuree(tempsRestant.Negate()));
            }
            else
            {
                MenuService.AfficherResultat("Temps restant", calculator.FormaterDuree(tempsRestant));

                var (jours, heures, minutes) = calculator.ConvertirEnDHM(tempsRestant);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n⏳ Compte à rebours :");
                Console.WriteLine($"   • Dans {jours} jour(s)");
                Console.WriteLine($"   • Dans {(int)tempsRestant.TotalHours} heure(s)");
                Console.WriteLine($"   • Dans {(int)tempsRestant.TotalMinutes} minute(s)");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Ajoute une durée à une date de départ
        /// </summary>
        static void AjouterDureeADate()
        {
            MenuService.AfficherTitreSection("Ajouter une durée à une date");

            DateTime dateDepart = ValidationService.DemanderDateHeure("📅 DATE DE DÉPART");
            TimeSpan duree = ValidationService.DemanderDuree("⏰ DURÉE À AJOUTER");

            DateTime dateArrivee = calculator.AjouterDuree(dateDepart, duree);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n📅 Date de départ : {dateDepart:dd/MM/yyyy HH:mm:ss}");
            Console.WriteLine($"➕ Durée ajoutée   : {calculator.FormaterDuree(duree)}");
            Console.WriteLine($"═══════════════════════════════════════");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"📅 Date d'arrivée  : {dateArrivee:dd/MM/yyyy HH:mm:ss}");
            Console.ResetColor();
        }
    }
}
