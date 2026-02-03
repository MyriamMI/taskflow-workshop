using System;

namespace Calculatrice.Services
{
    /// <summary>
    /// Service de gestion du menu interactif
    /// </summary>
    public static class MenuService
    {
        /// <summary>
        /// Affiche le menu principal
        /// </summary>
        public static void AfficherMenuPrincipal()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
╔═══════════════════════════════════════════════╗
║                                               ║
║      ⏱️  CALCULATRICE DE TEMPS & DURÉES       ║
║                                               ║
║         Workshop Blazor Full Stack            ║
║              Module 1 - C# .NET 8             ║
║                                               ║
╚═══════════════════════════════════════════════╝
            ");
            Console.ResetColor();

            Console.WriteLine("\n📋 MENU PRINCIPAL\n");
            Console.WriteLine("  1️⃣  Additionner deux durées");
            Console.WriteLine("  2️⃣  Soustraire deux durées");
            Console.WriteLine("  3️⃣  Calculer la durée entre deux dates");
            Console.WriteLine("  4️⃣  Calculer les jours ouvrables entre deux dates");
            Console.WriteLine("  5️⃣  Calculer le temps restant jusqu'à une date");
            Console.WriteLine("  6️⃣  Ajouter une durée à une date");
            Console.WriteLine("  0️⃣  Quitter\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("👉 Votre choix : ");
            Console.ResetColor();
        }

        /// <summary>
        /// Affiche un titre de section
        /// </summary>
        /// <param name="titre">Titre à afficher</param>
        public static void AfficherTitreSection(string titre)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"═══ {titre.ToUpper()} ═══");
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>
        /// Affiche un résultat avec mise en forme
        /// </summary>
        /// <param name="label">Label du résultat</param>
        /// <param name="valeur">Valeur à afficher</param>
        public static void AfficherResultat(string label, string valeur)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("✅ ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{label} : ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(valeur);
            Console.ResetColor();
        }

        /// <summary>
        /// Affiche un message d'erreur
        /// </summary>
        /// <param name="message">Message d'erreur</param>
        public static void AfficherErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ Erreur : {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Affiche un message d'information
        /// </summary>
        /// <param name="message">Message à afficher</param>
        public static void AfficherInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n💡 {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Pause l'exécution et attend une touche
        /// </summary>
        public static void AttendreUtilisateur()
        {
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }

        /// <summary>
        /// Affiche un message de bienvenue
        /// </summary>
        public static void AfficherBienvenue()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n🎉 Bienvenue dans la Calculatrice de Temps et Durées !");
            Console.WriteLine("Cet outil vous permet de réaliser divers calculs sur les dates et heures.\n");
            Console.ResetColor();
        }

        /// <summary>
        /// Affiche un message d'au revoir
        /// </summary>
        public static void AfficherAuRevoir()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
╔═══════════════════════════════════════════════╗
║                                               ║
║          Merci d'avoir utilisé la             ║
║       Calculatrice de Temps & Durées !        ║
║                                               ║
║              À bientôt ! 👋                   ║
║                                               ║
╚═══════════════════════════════════════════════╝
            ");
            Console.ResetColor();
        }
    }
}
