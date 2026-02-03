using System;
using CarteVisite.Models;

namespace CarteVisite.Services
{
    /// <summary>
    /// Service d'affichage formaté de la carte de visite
    /// </summary>
    public static class AffichageService
    {
        /// <summary>
        /// Affiche une carte de visite élégante dans la console
        /// </summary>
        /// <param name="personne">Personne dont afficher la carte</param>
        public static void AfficherCarteVisite(Personne personne)
        {
            Console.Clear();
            Console.WriteLine();

            // Bordure supérieure
            AfficherLigneSeparation('╔', '═', '╗', 60);

            // Titre de la carte
            Console.ForegroundColor = ConsoleColor.Cyan;
            AfficherLigneCentree("CARTE DE VISITE PROFESSIONNELLE", 60);
            Console.ResetColor();

            AfficherLigneSeparation('╠', '═', '╣', 60);

            // Nom complet (en gras simulé avec couleur)
            Console.ForegroundColor = ConsoleColor.White;
            AfficherLigneCentree(personne.NomComplet.ToUpper(), 60);
            Console.ResetColor();

            // Titre professionnel
            if (!string.IsNullOrWhiteSpace(personne.Titre))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                AfficherLigneCentree(personne.Titre, 60);
                Console.ResetColor();
            }

            AfficherLigneSeparation('╟', '─', '╢', 60);

            // Informations de contact
            if (!string.IsNullOrWhiteSpace(personne.Entreprise))
            {
                AfficherInfo("🏢 Entreprise", personne.Entreprise);
            }

            AfficherInfo("📧 Email", personne.Email);

            if (!string.IsNullOrWhiteSpace(personne.Telephone))
            {
                AfficherInfo("📱 Téléphone", personne.Telephone);
            }

            if (!string.IsNullOrWhiteSpace(personne.SiteWeb))
            {
                AfficherInfo("🌐 Site Web", personne.SiteWeb);
            }

            // Bordure inférieure
            AfficherLigneSeparation('╚', '═', '╝', 60);

            Console.WriteLine();
        }

        /// <summary>
        /// Affiche une ligne de séparation avec bordures
        /// </summary>
        private static void AfficherLigneSeparation(char debut, char milieu, char fin, int largeur)
        {
            Console.Write("║ " + debut);
            Console.Write(new string(milieu, largeur - 4));
            Console.WriteLine(fin + " ║");
        }

        /// <summary>
        /// Affiche un texte centré dans une ligne
        /// </summary>
        private static void AfficherLigneCentree(string texte, int largeur)
        {
            int espacesGauche = (largeur - 4 - texte.Length) / 2;
            int espacesDroite = largeur - 4 - texte.Length - espacesGauche;

            Console.Write("║ ║");
            Console.Write(new string(' ', espacesGauche));
            Console.Write(texte);
            Console.Write(new string(' ', espacesDroite));
            Console.WriteLine("║ ║");
        }

        /// <summary>
        /// Affiche une information avec label et valeur
        /// </summary>
        private static void AfficherInfo(string label, string valeur)
        {
            Console.Write("║ ║  ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(label.PadRight(15));
            Console.ResetColor();
            Console.Write(": ");
            Console.WriteLine(valeur.PadRight(38) + "║ ║");
        }

        /// <summary>
        /// Affiche le menu principal
        /// </summary>
        public static void AfficherMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║     GÉNÉRATEUR DE CARTE DE VISITE      ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\nNous allons créer votre carte de visite professionnelle.");
            Console.WriteLine("Veuillez remplir les informations suivantes :\n");
        }

        /// <summary>
        /// Affiche un message de confirmation
        /// </summary>
        public static void AfficherMessageSucces()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✅ Carte de visite créée avec succès !");
            Console.ResetColor();
        }

        /// <summary>
        /// Affiche un message d'erreur
        /// </summary>
        public static void AfficherMessageErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ Erreur : {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Demande une confirmation à l'utilisateur
        /// </summary>
        /// <param name="message">Message de confirmation</param>
        /// <returns>True si l'utilisateur confirme</returns>
        public static bool DemanderConfirmation(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"\n{message} (O/N) : ");
            Console.ResetColor();

            string? reponse = Console.ReadLine()?.Trim().ToUpper();
            return reponse == "O" || reponse == "OUI";
        }
    }
}
