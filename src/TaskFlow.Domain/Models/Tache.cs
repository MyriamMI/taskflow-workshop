using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Models
{
    /// <summary>
    /// Représente une tâche dans le système TaskFlow
    /// </summary>
    public class Tache
    {
        /// <summary>
        /// Identifiant unique de la tâche
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Titre de la tâche
        /// </summary>
        [Required(ErrorMessage = "Le titre est obligatoire")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Le titre doit contenir entre 3 et 100 caracteres")]
        public string Titre { get; set; }

        /// <summary>
        /// Description détaillée de la tâche
        /// </summary>
        [StringLength(500, ErrorMessage = "La description ne peut pas depasser 500 caracteres")]
        public string? Description { get; set; }

        /// <summary>
        /// Date de création de la tâche
        /// </summary>
        public DateTime DateCreation { get; set; }

        /// <summary>
        /// Date d'échéance de la tâche
        /// </summary>
        public DateTime? DateEcheance { get; set; }

        /// <summary>
        /// Date de completion (quand la tâche a été terminée)
        /// </summary>
        public DateTime? DateCompletion { get; set; }

        /// <summary>
        /// Niveau de priorité de la tâche
        /// </summary>
        public PrioriteEnum Priorite { get; set; }

        /// <summary>
        /// Catégorie de la tâche
        /// </summary>
        public Categorie? Categorie { get; set; }

        /// <summary>
        /// Utilisateur assigné à la tâche
        /// </summary>
        public Utilisateur? Utilisateur { get; set; }

        /// <summary>
        /// Tags associés à la tâche
        /// </summary>
        public List<Tag> Tags { get; set; }

        /// <summary>
        /// Indique si la tâche est terminée
        /// </summary>
        public bool EstTerminee { get; set; }

        /// <summary>
        /// Notes additionnelles
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Tache()
        {
            Titre = string.Empty;
            DateCreation = DateTime.Now;
            Priorite = PrioriteEnum.Moyenne;
            Tags = new List<Tag>();
            EstTerminee = false;
        }

        /// <summary>
        /// Constructeur avec titre
        /// </summary>
        /// <param name="titre">Titre de la tâche</param>
        public Tache(string titre) : this()
        {
            Titre = titre;
        }

        /// <summary>
        /// Indique si la tâche est en retard
        /// (échéance dépassée et pas encore terminée)
        /// </summary>
        public bool EstEnRetard
        {
            get
            {
                if (EstTerminee || !DateEcheance.HasValue)
                    return false;

                return DateTime.Now > DateEcheance.Value;
            }
        }

        /// <summary>
        /// Indique si la tâche arrive à échéance bientôt (dans les 7 jours)
        /// </summary>
        public bool EstProche
        {
            get
            {
                if (EstTerminee || !DateEcheance.HasValue)
                    return false;

                TimeSpan delai = DateEcheance.Value - DateTime.Now;
                return delai.TotalDays >= 0 && delai.TotalDays <= 7;
            }
        }

        /// <summary>
        /// Nombre de jours restants avant l'échéance
        /// (négatif si en retard)
        /// </summary>
        public int? JoursRestants
        {
            get
            {
                if (!DateEcheance.HasValue)
                    return null;

                TimeSpan delai = DateEcheance.Value - DateTime.Now;
                return (int)delai.TotalDays;
            }
        }

        /// <summary>
        /// Durée entre création et completion
        /// </summary>
        public TimeSpan? DureeExecution
        {
            get
            {
                if (!DateCompletion.HasValue)
                    return null;

                return DateCompletion.Value - DateCreation;
            }
        }

        /// <summary>
        /// Marque la tâche comme terminée
        /// </summary>
        public void Terminer()
        {
            EstTerminee = true;
            DateCompletion = DateTime.Now;
        }

        /// <summary>
        /// Réouvre une tâche terminée
        /// </summary>
        public void Reouvrir()
        {
            EstTerminee = false;
            DateCompletion = null;
        }

        /// <summary>
        /// Ajoute un tag à la tâche (si pas déjà présent)
        /// </summary>
        /// <param name="tag">Tag à ajouter</param>
        public void AjouterTag(Tag tag)
        {
            if (!Tags.Contains(tag))
            {
                Tags.Add(tag);
            }
        }

        /// <summary>
        /// Retire un tag de la tâche
        /// </summary>
        /// <param name="tag">Tag à retirer</param>
        public void RetirerTag(Tag tag)
        {
            Tags.Remove(tag);
        }

        /// <summary>
        /// Vérifie si la tâche possède un tag donné
        /// </summary>
        /// <param name="nomTag">Nom du tag (insensible à la casse)</param>
        /// <returns>True si le tag est présent</returns>
        public bool PossedeTag(string nomTag)
        {
            string nomNormalise = nomTag.ToLower().Trim();
            return Tags.Exists(t => t.NomNormalise == nomNormalise);
        }

        /// <summary>
        /// Représentation textuelle de la tâche
        /// </summary>
        public override string ToString()
        {
            string statut = EstTerminee ? "✅" : EstEnRetard ? "🔴" : EstProche ? "🟡" : "⚪";
            string priorite = Priorite switch
            {
                PrioriteEnum.Basse => "⬇️",
                PrioriteEnum.Moyenne => "➡️",
                PrioriteEnum.Haute => "⬆️",
                PrioriteEnum.Critique => "🔥",
                _ => ""
            };

            return $"{statut} {priorite} [{Id}] {Titre}";
        }
    }
}
