using System;

namespace CarteVisite.Models
{
    /// <summary>
    /// Représente une personne avec ses informations de contact
    /// </summary>
    public class Personne
    {
        /// <summary>
        /// Nom de la personne
        /// </summary>
        public string Nom { get; set; }

        /// <summary>
        /// Prénom de la personne
        /// </summary>
        public string Prenom { get; set; }

        /// <summary>
        /// Titre professionnel (ex: Développeur .NET, Designer UX/UI)
        /// </summary>
        public string Titre { get; set; }

        /// <summary>
        /// Adresse email professionnelle
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Numéro de téléphone
        /// </summary>
        public string Telephone { get; set; }

        /// <summary>
        /// Nom de l'entreprise ou organisation
        /// </summary>
        public string Entreprise { get; set; }

        /// <summary>
        /// Site web ou portfolio
        /// </summary>
        public string SiteWeb { get; set; }

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Personne()
        {
            Nom = string.Empty;
            Prenom = string.Empty;
            Titre = string.Empty;
            Email = string.Empty;
            Telephone = string.Empty;
            Entreprise = string.Empty;
            SiteWeb = string.Empty;
        }

        /// <summary>
        /// Constructeur avec tous les paramètres
        /// </summary>
        public Personne(string nom, string prenom, string titre, string email,
                       string telephone, string entreprise, string siteWeb)
        {
            Nom = nom;
            Prenom = prenom;
            Titre = titre;
            Email = email;
            Telephone = telephone;
            Entreprise = entreprise;
            SiteWeb = siteWeb;
        }

        /// <summary>
        /// Retourne le nom complet (Prénom + Nom)
        /// </summary>
        public string NomComplet => $"{Prenom} {Nom}";

        /// <summary>
        /// Vérifie si toutes les informations essentielles sont renseignées
        /// </summary>
        public bool EstComplete()
        {
            return !string.IsNullOrWhiteSpace(Nom) &&
                   !string.IsNullOrWhiteSpace(Prenom) &&
                   !string.IsNullOrWhiteSpace(Email);
        }
    }
}
