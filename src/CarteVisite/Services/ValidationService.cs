using System;
using System.Text.RegularExpressions;

namespace CarteVisite.Services
{
    /// <summary>
    /// Service de validation des données utilisateur
    /// </summary>
    public static class ValidationService
    {
        /// <summary>
        /// Valide une adresse email
        /// </summary>
        /// <param name="email">Adresse email à valider</param>
        /// <returns>True si l'email est valide</returns>
        public static bool EstEmailValide(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Pattern regex pour validation email basique
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        /// <summary>
        /// Valide un numéro de téléphone belge
        /// </summary>
        /// <param name="telephone">Numéro de téléphone</param>
        /// <returns>True si le numéro est valide</returns>
        public static bool EstTelephoneValide(string telephone)
        {
            if (string.IsNullOrWhiteSpace(telephone))
                return false;

            // Supprime les espaces, points, tirets pour la validation
            string telephoneNettoye = telephone.Replace(" ", "")
                                              .Replace(".", "")
                                              .Replace("-", "")
                                              .Replace("/", "");

            // Accepte formats belges: 04XX/XX.XX.XX ou +32 4XX XX XX XX
            // Format simple: commence par 0 ou +32, 9-13 chiffres
            return Regex.IsMatch(telephoneNettoye, @"^(\+32|0)[1-9]\d{7,11}$");
        }

        /// <summary>
        /// Valide une URL de site web
        /// </summary>
        /// <param name="url">URL à valider</param>
        /// <returns>True si l'URL est valide</returns>
        public static bool EstUrlValide(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return true; // Site web optionnel

            return Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult) &&
                   (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>
        /// Valide qu'une chaîne n'est pas vide et a une longueur minimale
        /// </summary>
        /// <param name="valeur">Valeur à valider</param>
        /// <param name="longueurMin">Longueur minimale requise</param>
        /// <returns>True si la valeur est valide</returns>
        public static bool EstNonVideEtLongue(string valeur, int longueurMin = 2)
        {
            return !string.IsNullOrWhiteSpace(valeur) && valeur.Trim().Length >= longueurMin;
        }

        /// <summary>
        /// Demande à l'utilisateur de saisir une valeur avec validation
        /// </summary>
        /// <param name="message">Message à afficher</param>
        /// <param name="validateur">Fonction de validation</param>
        /// <param name="messageErreur">Message d'erreur si validation échoue</param>
        /// <param name="estObligatoire">Indique si la saisie est obligatoire</param>
        /// <returns>Valeur saisie et validée</returns>
        public static string DemanderSaisieValidee(string message, Func<string, bool> validateur,
                                                   string messageErreur, bool estObligatoire = true)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(message);
                Console.ResetColor();

                string? saisie = Console.ReadLine()?.Trim();

                // Si la saisie est vide et non obligatoire, on accepte
                if (string.IsNullOrWhiteSpace(saisie) && !estObligatoire)
                {
                    return string.Empty;
                }

                // Validation
                if (validateur(saisie ?? string.Empty))
                {
                    return saisie ?? string.Empty;
                }

                // Affiche l'erreur et redemande
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ {messageErreur}");
                Console.ResetColor();
            }
        }
    }
}
