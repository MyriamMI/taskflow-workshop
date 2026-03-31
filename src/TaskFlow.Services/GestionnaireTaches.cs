using System;
using System.Collections.Generic;
using System.Linq;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Enums;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Services
{
    /// <summary>
    /// Service de gestion des tâches (CRUD + recherche + statistiques)
    /// Implémente ITacheService pour l'injection de dépendances
    /// </summary>
    public class GestionnaireTaches : ITacheService
    {
        private readonly List<Tache> _taches;
        private int _prochainId;

        /// <summary>
        /// Constructeur
        /// </summary>
        public GestionnaireTaches()
        {
            _taches = new List<Tache>();
            _prochainId = 1;
        }

        #region CRUD (Create, Read, Update, Delete)

        /// <summary>
        /// Ajoute une nouvelle tâche
        /// </summary>
        /// <param name="tache">Tâche à ajouter</param>
        /// <returns>Tâche ajoutée avec ID assigné</returns>
        public Tache AjouterTache(Tache tache)
        {
            if (tache == null)
                throw new ArgumentNullException(nameof(tache));

            if (string.IsNullOrWhiteSpace(tache.Titre))
                throw new ArgumentException("Le titre de la tâche est obligatoire.", nameof(tache));

            tache.Id = _prochainId++;
            tache.DateCreation = DateTime.Now;
            _taches.Add(tache);

            return tache;
        }

        /// <summary>
        /// Obtient toutes les tâches
        /// </summary>
        /// <returns>Liste de toutes les tâches</returns>
        public List<Tache> ObtenirToutesLesTaches()
        {
            return new List<Tache>(_taches); // Copie pour éviter les modifications externes
        }

        /// <summary>
        /// Obtient une tâche par son ID
        /// </summary>
        /// <param name="id">ID de la tâche</param>
        /// <returns>Tâche trouvée ou null</returns>
        public Tache? ObtenirTacheParId(int id)
        {
            return _taches.FirstOrDefault(t => t.Id == id);
        }

        /// <summary>
        /// Met à jour une tâche existante
        /// </summary>
        /// <param name="tache">Tâche avec modifications</param>
        /// <returns>True si la mise à jour a réussi</returns>
        public bool MettreAJourTache(Tache tache)
        {
            if (tache == null)
                throw new ArgumentNullException(nameof(tache));

            var tacheExistante = ObtenirTacheParId(tache.Id);
            if (tacheExistante == null)
                return false;

            // Mise à jour des propriétés
            tacheExistante.Titre = tache.Titre;
            tacheExistante.Description = tache.Description;
            tacheExistante.DateEcheance = tache.DateEcheance;
            tacheExistante.Priorite = tache.Priorite;
            tacheExistante.Categorie = tache.Categorie;
            tacheExistante.Utilisateur = tache.Utilisateur;
            tacheExistante.Tags = tache.Tags;
            tacheExistante.Notes = tache.Notes;

            return true;
        }

        /// <summary>
        /// Supprime une tâche
        /// </summary>
        /// <param name="id">ID de la tâche à supprimer</param>
        /// <returns>True si la suppression a réussi</returns>
        public bool SupprimerTache(int id)
        {
            var tache = ObtenirTacheParId(id);
            if (tache == null)
                return false;

            return _taches.Remove(tache);
        }

        /// <summary>
        /// Marque une tâche comme terminée
        /// </summary>
        /// <param name="id">ID de la tâche</param>
        /// <returns>True si réussi</returns>
        public bool TerminerTache(int id)
        {
            var tache = ObtenirTacheParId(id);
            if (tache == null)
                return false;

            tache.Terminer();
            return true;
        }

        /// <summary>
        /// Réouvre une tâche terminée
        /// </summary>
        /// <param name="id">ID de la tâche</param>
        /// <returns>True si réussi</returns>
        public bool ReouvrirTache(int id)
        {
            var tache = ObtenirTacheParId(id);
            if (tache == null)
                return false;

            tache.Reouvrir();
            return true;
        }

        #endregion

        #region Recherche et Filtrage

        /// <summary>
        /// Recherche des tâches par titre (contient le texte)
        /// </summary>
        /// <param name="recherche">Texte à rechercher</param>
        /// <returns>Liste des tâches correspondantes</returns>
        public List<Tache> RechercherParTitre(string recherche)
        {
            if (string.IsNullOrWhiteSpace(recherche))
                return ObtenirToutesLesTaches();

            recherche = recherche.ToLower();
            return _taches.Where(t => t.Titre.ToLower().Contains(recherche)).ToList();
        }

        /// <summary>
        /// Filtre les tâches par catégorie
        /// </summary>
        /// <param name="nomCategorie">Nom de la catégorie</param>
        /// <returns>Liste des tâches de cette catégorie</returns>
        public List<Tache> FiltrerParCategorie(string nomCategorie)
        {
            if (string.IsNullOrWhiteSpace(nomCategorie))
                return ObtenirToutesLesTaches();

            nomCategorie = nomCategorie.ToLower();
            return _taches.Where(t => t.Categorie != null &&
                                     t.Categorie.Nom.ToLower() == nomCategorie).ToList();
        }

        /// <summary>
        /// Filtre les tâches par priorité
        /// </summary>
        /// <param name="priorite">Niveau de priorité</param>
        /// <returns>Liste des tâches de cette priorité</returns>
        public List<Tache> FiltrerParPriorite(PrioriteEnum priorite)
        {
            return _taches.Where(t => t.Priorite == priorite).ToList();
        }

        /// <summary>
        /// Filtre les tâches par tag
        /// </summary>
        /// <param name="nomTag">Nom du tag</param>
        /// <returns>Liste des tâches ayant ce tag</returns>
        public List<Tache> FiltrerParTag(string nomTag)
        {
            if (string.IsNullOrWhiteSpace(nomTag))
                return ObtenirToutesLesTaches();

            return _taches.Where(t => t.PossedeTag(nomTag)).ToList();
        }

        /// <summary>
        /// Obtient les tâches terminées
        /// </summary>
        /// <returns>Liste des tâches terminées</returns>
        public List<Tache> ObtenirTachesTerminees()
        {
            return _taches.Where(t => t.EstTerminee).ToList();
        }

        /// <summary>
        /// Obtient les tâches en cours (non terminées)
        /// </summary>
        /// <returns>Liste des tâches en cours</returns>
        public List<Tache> ObtenirTachesEnCours()
        {
            return _taches.Where(t => !t.EstTerminee).ToList();
        }

        /// <summary>
        /// Obtient les tâches en retard
        /// </summary>
        /// <returns>Liste des tâches en retard</returns>
        public List<Tache> ObtenirTachesEnRetard()
        {
            return _taches.Where(t => t.EstEnRetard).ToList();
        }

        /// <summary>
        /// Obtient les tâches proches de l'échéance (dans les 7 jours)
        /// </summary>
        /// <returns>Liste des tâches proches</returns>
        public List<Tache> ObtenirTachesProches()
        {
            return _taches.Where(t => t.EstProche).ToList();
        }

        #endregion

        #region Statistiques

        /// <summary>
        /// Compte le nombre total de tâches
        /// </summary>
        /// <returns>Nombre de tâches</returns>
        public int CompterTaches()
        {
            return _taches.Count;
        }

        /// <summary>
        /// Compte le nombre de tâches terminées
        /// </summary>
        /// <returns>Nombre de tâches terminées</returns>
        public int CompterTachesTerminees()
        {
            return _taches.Count(t => t.EstTerminee);
        }

        /// <summary>
        /// Compte le nombre de tâches en cours
        /// </summary>
        /// <returns>Nombre de tâches en cours</returns>
        public int CompterTachesEnCours()
        {
            return _taches.Count(t => !t.EstTerminee);
        }

        /// <summary>
        /// Calcule le pourcentage de tâches terminées
        /// </summary>
        /// <returns>Pourcentage (0-100)</returns>
        public double CalculerPourcentageTerminees()
        {
            if (_taches.Count == 0)
                return 0;

            return (double)CompterTachesTerminees() / _taches.Count * 100;
        }

        /// <summary>
        /// Obtient la répartition des tâches par priorité
        /// </summary>
        /// <returns>Dictionnaire priorité -> nombre de tâches</returns>
        public Dictionary<PrioriteEnum, int> ObtenirRepartitionParPriorite()
        {
            return _taches.GroupBy(t => t.Priorite)
                         .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <summary>
        /// Obtient la répartition des tâches par catégorie
        /// </summary>
        /// <returns>Dictionnaire catégorie -> nombre de tâches</returns>
        public Dictionary<string, int> ObtenirRepartitionParCategorie()
        {
            return _taches.Where(t => t.Categorie != null)
                         .GroupBy(t => t.Categorie!.Nom)
                         .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <summary>
        /// Obtient tous les tags utilisés avec leur fréquence
        /// </summary>
        /// <returns>Dictionnaire tag -> nombre d'utilisations</returns>
        public Dictionary<string, int> ObtenirTagsAvecFrequence()
        {
            return _taches.SelectMany(t => t.Tags)
                         .GroupBy(tag => tag.Nom)
                         .ToDictionary(g => g.Key, g => g.Count());
        }

        #endregion

        #region Tri

        /// <summary>
        /// Trie les tâches par date d'échéance (croissant)
        /// </summary>
        /// <param name="taches">Liste de tâches à trier</param>
        /// <returns>Liste triée</returns>
        public List<Tache> TrierParEcheance(List<Tache> taches)
        {
            return taches.OrderBy(t => t.DateEcheance ?? DateTime.MaxValue).ToList();
        }

        /// <summary>
        /// Trie les tâches par priorité (décroissant)
        /// </summary>
        /// <param name="taches">Liste de tâches à trier</param>
        /// <returns>Liste triée</returns>
        public List<Tache> TrierParPriorite(List<Tache> taches)
        {
            return taches.OrderByDescending(t => t.Priorite).ToList();
        }

        /// <summary>
        /// Trie les tâches par date de création (plus récent d'abord)
        /// </summary>
        /// <param name="taches">Liste de tâches à trier</param>
        /// <returns>Liste triée</returns>
        public List<Tache> TrierParDateCreation(List<Tache> taches)
        {
            return taches.OrderByDescending(t => t.DateCreation).ToList();
        }

        #endregion
    }
}
