using System;
using System.Globalization;

namespace Calculatrice.Services
{
    /// <summary>
    /// Service de validation et de saisie des données
    /// </summary>
    public static class ValidationService
    {
        /// <summary>
        /// Demande la saisie d'un nombre entier avec validation
        /// </summary>
        /// <param name="message">Message à afficher</param>
        /// <param name="min">Valeur minimale (optionnelle)</param>
        /// <param name="max">Valeur maximale (optionnelle)</param>
        /// <returns>Nombre entier saisi</returns>
        public static int DemanderEntier(string message, int? min = null, int? max = null)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(message);
                Console.ResetColor();

                string? saisie = Console.ReadLine();

                if (int.TryParse(saisie, out int valeur))
                {
                    // Vérification des bornes
                    if (min.HasValue && valeur < min.Value)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ La valeur doit être supérieure ou égale à {min.Value}");
                        Console.ResetColor();
                        continue;
                    }

                    if (max.HasValue && valeur > max.Value)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ La valeur doit être inférieure ou égale à {max.Value}");
                        Console.ResetColor();
                        continue;
                    }

                    return valeur;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Veuillez entrer un nombre entier valide.");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Demande la saisie d'une date avec validation
        /// </summary>
        /// <param name="message">Message à afficher</param>
        /// <returns>Date saisie</returns>
        public static DateTime DemanderDate(string message)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{message} (format: jj/mm/aaaa) : ");
                Console.ResetColor();

                string? saisie = Console.ReadLine();

                // Essayer plusieurs formats de date
                string[] formats = {
                    "dd/MM/yyyy",
                    "dd-MM-yyyy",
                    "dd.MM.yyyy",
                    "yyyy-MM-dd"
                };

                if (DateTime.TryParseExact(saisie, formats, CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Format de date invalide. Utilisez le format jj/mm/aaaa (ex: 25/12/2024)");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Demande la saisie d'une heure avec validation
        /// </summary>
        /// <param name="message">Message à afficher</param>
        /// <returns>Heure saisie</returns>
        public static TimeSpan DemanderHeure(string message)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{message} (format: hh:mm:ss ou hh:mm) : ");
                Console.ResetColor();

                string? saisie = Console.ReadLine();

                if (TimeSpan.TryParse(saisie, out TimeSpan heure))
                {
                    return heure;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Format d'heure invalide. Utilisez hh:mm:ss (ex: 14:30:00) ou hh:mm (ex: 14:30)");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Demande la saisie d'une date et heure complète
        /// </summary>
        /// <param name="message">Message à afficher</param>
        /// <returns>Date et heure saisies</returns>
        public static DateTime DemanderDateHeure(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();

            DateTime date = DemanderDate("📅 Date");
            TimeSpan heure = DemanderHeure("🕐 Heure");

            return date.Add(heure);
        }

        /// <summary>
        /// Demande la saisie d'une durée (heures, minutes, secondes)
        /// </summary>
        /// <param name="message">Message à afficher</param>
        /// <returns>Durée saisie</returns>
        public static TimeSpan DemanderDuree(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();

            int heures = DemanderEntier("⏰ Heures : ", 0);
            int minutes = DemanderEntier("⏰ Minutes : ", 0, 59);
            int secondes = DemanderEntier("⏰ Secondes : ", 0, 59);

            return new TimeSpan(heures, minutes, secondes);
        }

        /// <summary>
        /// Demande une confirmation de type Oui/Non
        /// </summary>
        /// <param name="message">Message de confirmation</param>
        /// <returns>True si l'utilisateur répond Oui</returns>
        public static bool DemanderConfirmation(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{message} (O/N) : ");
            Console.ResetColor();

            string? reponse = Console.ReadLine()?.Trim().ToUpper();
            return reponse == "O" || reponse == "OUI";
        }

        /// <summary>
        /// Demande un choix dans un menu (numéro)
        /// </summary>
        /// <param name="min">Valeur minimale du choix</param>
        /// <param name="max">Valeur maximale du choix</param>
        /// <returns>Choix sélectionné</returns>
        public static int DemanderChoixMenu(int min, int max)
        {
            return DemanderEntier("👉 Votre choix : ", min, max);
        }
    }
}
