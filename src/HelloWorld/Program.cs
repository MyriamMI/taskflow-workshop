using System;

namespace HelloWorld
{
    /// <summary>
    /// Programme de démonstration des concepts de base C#
    /// - Types de base (string, int, DateTime)
    /// - Affichage console avec couleurs
    /// - Interaction utilisateur
    /// - Interpolation de chaînes
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // Affichage du logo avec couleurs
            AfficherLogo();

            // Variables de base
            string nomApplication = "TaskFlow Pro";
            string version = "1.0.0";
            DateTime dateActuelle = DateTime.Now;

            // Affichage des informations avec couleurs
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n📦 Bienvenue dans {nomApplication} v{version}");
            Console.ResetColor();

            Console.WriteLine($"📅 Date : {dateActuelle:dd/MM/yyyy HH:mm:ss}");
            Console.WriteLine($"💻 Plateforme : {Environment.OSVersion.Platform}");
            Console.WriteLine($"🌍 Langage : C# {Environment.Version}");

            // Interaction utilisateur
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n👤 Entrez votre nom : ");
            Console.ResetColor();

            string? nomUtilisateur = Console.ReadLine();

            // Validation de l'entrée
            if (string.IsNullOrWhiteSpace(nomUtilisateur))
            {
                nomUtilisateur = "Invité";
            }

            // Message personnalisé avec calcul de l'heure
            AfficherMessagePersonnalise(nomUtilisateur);

            // Démonstration de calculs simples
            DemonstrationCalculs();

            // Message de fin
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✅ Programme terminé avec succès !");
            Console.ResetColor();

            Console.WriteLine("\nAppuyez sur une touche pour quitter...");
            Console.ReadKey();
        }

        /// <summary>
        /// Affiche un logo ASCII coloré
        /// </summary>
        static void AfficherLogo()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
╔════════════════════════════════════════════╗
║                                            ║
║      🎓  MODULE 1 - INTRO C# & .NET 8      ║
║                                            ║
║         Workshop Blazor Full Stack         ║
║              IFAPME X75/X77                ║
║                                            ║
╚════════════════════════════════════════════╝
            ");
            Console.ResetColor();
        }

        /// <summary>
        /// Affiche un message personnalisé en fonction de l'heure
        /// </summary>
        /// <param name="nom">Nom de l'utilisateur</param>
        static void AfficherMessagePersonnalise(string nom)
        {
            int heureActuelle = DateTime.Now.Hour;
            string salutation;

            // Structure conditionnelle if/else
            if (heureActuelle < 12)
            {
                salutation = "Bonjour";
            }
            else if (heureActuelle < 18)
            {
                salutation = "Bon après-midi";
            }
            else
            {
                salutation = "Bonsoir";
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n👋 {salutation}, {nom} !");
            Console.ResetColor();

            // Calcul du temps écoulé dans la journée
            TimeSpan tempsEcoule = DateTime.Now.TimeOfDay;
            double pourcentageJournee = (tempsEcoule.TotalHours / 24.0) * 100;

            Console.WriteLine($"⏰ Il est {DateTime.Now:HH:mm}");
            Console.WriteLine($"📊 La journée est écoulée à {pourcentageJournee:F1}%");
        }

        /// <summary>
        /// Démontre les opérations de calcul de base
        /// </summary>
        static void DemonstrationCalculs()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n🔢 Démonstration de calculs simples :");
            Console.ResetColor();

            int a = 10;
            int b = 3;

            // Opérations arithmétiques
            Console.WriteLine($"   {a} + {b} = {a + b}");
            Console.WriteLine($"   {a} - {b} = {a - b}");
            Console.WriteLine($"   {a} × {b} = {a * b}");
            Console.WriteLine($"   {a} ÷ {b} = {a / b} (division entière)");
            Console.WriteLine($"   {a} ÷ {b} = {(double)a / b:F2} (division réelle)");
            Console.WriteLine($"   {a} % {b} = {a % b} (reste/modulo)");

            // Calcul de puissance
            double puissance = Math.Pow(a, b);
            Console.WriteLine($"   {a}^{b} = {puissance}");

            // Racine carrée
            double racine = Math.Sqrt(a);
            Console.WriteLine($"   √{a} = {racine:F2}");
        }
    }
}
