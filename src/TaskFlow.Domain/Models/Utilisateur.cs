using System;

namespace TaskFlow.Domain.Models
{
    /// <summary>
    /// Utilisateur du système TaskFlow
    /// </summary>
    public class Utilisateur
    {
        /// <summary>
        /// Identifiant unique de l'utilisateur
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nom d'utilisateur (login)
        /// </summary>
        public string NomUtilisateur { get; set; }

        /// <summary>
        /// Prénom de l'utilisateur
        /// </summary>
        public string Prenom { get; set; }

        /// <summary>
        /// Nom de famille de l'utilisateur
        /// </summary>
        public string Nom { get; set; }

        /// <summary>
        /// Adresse email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Date de création du compte
        /// </summary>
        public DateTime DateCreation { get; set; }

        /// <summary>
        /// Dernière connexion
        /// </summary>
        public DateTime? DerniereConnexion { get; set; }

        /// <summary>
        /// Indique si l'utilisateur est actif
        /// </summary>
        public bool EstActif { get; set; }

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Utilisateur()
        {
            NomUtilisateur = string.Empty;
            Prenom = string.Empty;
            Nom = string.Empty;
            Email = string.Empty;
            DateCreation = DateTime.Now;
            EstActif = true;
        }

        /// <summary>
        /// Nom complet de l'utilisateur
        /// </summary>
        public string NomComplet => $"{Prenom} {Nom}";

        /// <summary>
        /// Initiales de l'utilisateur (ex: JD pour John Doe)
        /// </summary>
        public string Initiales
        {
            get
            {
                string initialePrenom = !string.IsNullOrEmpty(Prenom) ? Prenom[0].ToString() : "";
                string initialeNom = !string.IsNullOrEmpty(Nom) ? Nom[0].ToString() : "";
                return $"{initialePrenom}{initialeNom}".ToUpper();
            }
        }

        /// <summary>
        /// Représentation textuelle de l'utilisateur
        /// </summary>
        public override string ToString()
        {
            return $"{NomComplet} (@{NomUtilisateur})";
        }
    }
}
