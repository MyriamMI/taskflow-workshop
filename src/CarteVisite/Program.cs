using System;
using CarteVisite.Models;
using CarteVisite.Services;

namespace CarteVisite
{
    /// <summary>
    /// Application de génération de carte de visite interactive
    /// Démontre :
    /// - Organisation du code en Models/Services
    /// - Validation des entrées utilisateur
    /// - Formatage d'affichage console
    /// - Programmation orientée objet
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            bool continuer = true;

            while (continuer)
            {
                try
                {
                    // Affichage du menu
                    AffichageService.AfficherMenu();

                    // Création d'une nouvelle personne
                    Personne personne = CollecterInformations();

                    // Vérification que les informations essentielles sont présentes
                    if (!personne.EstComplete())
                    {
                        AffichageService.AfficherMessageErreur(
                            "Informations incomplètes. Nom, prénom et email sont obligatoires.");
                        continue;
                    }

                    // Affichage de la carte de visite
                    AffichageService.AfficherCarteVisite(personne);

                    // Message de succès
                    AffichageService.AfficherMessageSucces();

                    // Demander si l'utilisateur veut créer une autre carte
                    continuer = AffichageService.DemanderConfirmation(
                        "Voulez-vous créer une autre carte de visite ?");
                }
                catch (Exception ex)
                {
                    AffichageService.AfficherMessageErreur($"Une erreur est survenue : {ex.Message}");
                    continuer = AffichageService.DemanderConfirmation("Voulez-vous réessayer ?");
                }
            }

            // Message de fin
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n👋 Merci d'avoir utilisé le générateur de carte de visite !");
            Console.WriteLine("À bientôt !\n");
            Console.ResetColor();

            Console.WriteLine("Appuyez sur une touche pour quitter...");
            Console.ReadKey();
        }

        /// <summary>
        /// Collecte toutes les informations de la personne avec validation
        /// </summary>
        /// <returns>Objet Personne avec les informations saisies</returns>
        static Personne CollecterInformations()
        {
            Personne personne = new Personne();

            // Nom (obligatoire)
            personne.Nom = ValidationService.DemanderSaisieValidee(
                "📝 Nom : ",
                (valeur) => ValidationService.EstNonVideEtLongue(valeur, 2),
                "Le nom doit contenir au moins 2 caractères.",
                estObligatoire: true
            );

            // Prénom (obligatoire)
            personne.Prenom = ValidationService.DemanderSaisieValidee(
                "📝 Prénom : ",
                (valeur) => ValidationService.EstNonVideEtLongue(valeur, 2),
                "Le prénom doit contenir au moins 2 caractères.",
                estObligatoire: true
            );

            // Titre professionnel (optionnel)
            personne.Titre = ValidationService.DemanderSaisieValidee(
                "💼 Titre professionnel (ex: Développeur .NET) : ",
                (valeur) => true, // Pas de validation stricte pour le titre
                "",
                estObligatoire: false
            );

            // Email (obligatoire avec validation)
            personne.Email = ValidationService.DemanderSaisieValidee(
                "📧 Email : ",
                ValidationService.EstEmailValide,
                "L'adresse email n'est pas valide. Format attendu : nom@domaine.com",
                estObligatoire: true
            );

            // Téléphone (optionnel avec validation)
            personne.Telephone = ValidationService.DemanderSaisieValidee(
                "📱 Téléphone (ex: 0477/12.34.56) : ",
                (valeur) => string.IsNullOrWhiteSpace(valeur) || ValidationService.EstTelephoneValide(valeur),
                "Le numéro de téléphone n'est pas valide. Format attendu : 04XX/XX.XX.XX",
                estObligatoire: false
            );

            // Entreprise (optionnel)
            personne.Entreprise = ValidationService.DemanderSaisieValidee(
                "🏢 Entreprise : ",
                (valeur) => true,
                "",
                estObligatoire: false
            );

            // Site web (optionnel avec validation)
            personne.SiteWeb = ValidationService.DemanderSaisieValidee(
                "🌐 Site web (ex: https://monsite.be) : ",
                (valeur) => string.IsNullOrWhiteSpace(valeur) || ValidationService.EstUrlValide(valeur),
                "L'URL n'est pas valide. Format attendu : https://exemple.com",
                estObligatoire: false
            );

            return personne;
        }
    }
}
