using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Enums;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Data
{
    /// <summary>
    /// Implementation de ITacheService utilisant Entity Framework Core et SQLite
    /// Remplace GestionnaireTaches (en memoire) par une vraie persistance en base
    /// </summary>
    public class TacheServiceEF : ITacheService
    {
        private readonly TaskFlowDbContext _context;

        public TacheServiceEF(TaskFlowDbContext context)
        {
            _context = context;
        }

        #region CRUD

        public Tache AjouterTache(Tache tache)
        {
            if (tache == null)
                throw new ArgumentNullException(nameof(tache));
            if (string.IsNullOrWhiteSpace(tache.Titre))
                throw new ArgumentException("Le titre est obligatoire.");

            tache.DateCreation = DateTime.Now;

            // Gerer la categorie existante ou nouvelle
            if (tache.Categorie != null && tache.Categorie.Id == 0)
            {
                var existante = _context.Categories.FirstOrDefault(c => c.Nom == tache.Categorie.Nom);
                if (existante != null)
                    tache.Categorie = existante;
            }

            // Gerer les tags existants ou nouveaux
            if (tache.Tags != null)
            {
                var tagsResolus = new List<Tag>();
                foreach (var tag in tache.Tags)
                {
                    if (tag.Id == 0)
                    {
                        var existant = _context.Tags.FirstOrDefault(t => t.Nom == tag.Nom);
                        tagsResolus.Add(existant ?? tag);
                    }
                    else
                    {
                        tagsResolus.Add(tag);
                    }
                }
                tache.Tags = tagsResolus;
            }

            _context.Taches.Add(tache);
            _context.SaveChanges();
            return tache;
        }

        public List<Tache> ObtenirToutesLesTaches()
        {
            return _context.Taches
                .Include(t => t.Categorie)
                .Include(t => t.Tags)
                .Include(t => t.Utilisateur)
                .ToList();
        }

        public Tache? ObtenirTacheParId(int id)
        {
            return _context.Taches
                .Include(t => t.Categorie)
                .Include(t => t.Tags)
                .Include(t => t.Utilisateur)
                .FirstOrDefault(t => t.Id == id);
        }

        public bool MettreAJourTache(Tache tache)
        {
            var existante = _context.Taches
                .Include(t => t.Tags)
                .FirstOrDefault(t => t.Id == tache.Id);

            if (existante == null) return false;

            existante.Titre = tache.Titre;
            existante.Description = tache.Description;
            existante.DateEcheance = tache.DateEcheance;
            existante.Priorite = tache.Priorite;
            existante.Notes = tache.Notes;

            // Gerer la categorie
            if (tache.Categorie != null)
            {
                if (tache.Categorie.Id == 0)
                {
                    var cat = _context.Categories.FirstOrDefault(c => c.Nom == tache.Categorie.Nom);
                    existante.Categorie = cat ?? tache.Categorie;
                }
                else
                {
                    existante.Categorie = tache.Categorie;
                }
            }

            // Gerer les tags
            existante.Tags.Clear();
            if (tache.Tags != null)
            {
                foreach (var tag in tache.Tags)
                {
                    var existantTag = tag.Id == 0
                        ? _context.Tags.FirstOrDefault(t => t.Nom == tag.Nom) ?? tag
                        : tag;
                    existante.Tags.Add(existantTag);
                }
            }

            _context.SaveChanges();
            return true;
        }

        public bool SupprimerTache(int id)
        {
            var tache = _context.Taches.Find(id);
            if (tache == null) return false;

            _context.Taches.Remove(tache);
            _context.SaveChanges();
            return true;
        }

        public bool TerminerTache(int id)
        {
            var tache = _context.Taches.Find(id);
            if (tache == null) return false;

            tache.Terminer();
            _context.SaveChanges();
            return true;
        }

        public bool ReouvrirTache(int id)
        {
            var tache = _context.Taches.Find(id);
            if (tache == null) return false;

            tache.Reouvrir();
            _context.SaveChanges();
            return true;
        }

        #endregion

        #region Recherche

        public List<Tache> RechercherParTitre(string recherche)
        {
            if (string.IsNullOrWhiteSpace(recherche))
                return ObtenirToutesLesTaches();

            return _context.Taches
                .Include(t => t.Categorie)
                .Include(t => t.Tags)
                .Where(t => t.Titre.ToLower().Contains(recherche.ToLower()))
                .ToList();
        }

        public List<Tache> FiltrerParCategorie(string nomCategorie)
        {
            if (string.IsNullOrWhiteSpace(nomCategorie))
                return ObtenirToutesLesTaches();

            return _context.Taches
                .Include(t => t.Categorie)
                .Include(t => t.Tags)
                .Where(t => t.Categorie != null && t.Categorie.Nom.ToLower() == nomCategorie.ToLower())
                .ToList();
        }

        public List<Tache> FiltrerParPriorite(PrioriteEnum priorite)
        {
            return _context.Taches
                .Include(t => t.Categorie)
                .Include(t => t.Tags)
                .Where(t => t.Priorite == priorite)
                .ToList();
        }

        public List<Tache> FiltrerParTag(string nomTag)
        {
            if (string.IsNullOrWhiteSpace(nomTag))
                return ObtenirToutesLesTaches();

            return _context.Taches
                .Include(t => t.Categorie)
                .Include(t => t.Tags)
                .Where(t => t.Tags.Any(tag => tag.Nom.ToLower() == nomTag.ToLower()))
                .ToList();
        }

        public List<Tache> ObtenirTachesTerminees() =>
            ObtenirToutesLesTaches().Where(t => t.EstTerminee).ToList();

        public List<Tache> ObtenirTachesEnCours() =>
            ObtenirToutesLesTaches().Where(t => !t.EstTerminee).ToList();

        public List<Tache> ObtenirTachesEnRetard() =>
            ObtenirToutesLesTaches().Where(t => t.EstEnRetard).ToList();

        public List<Tache> ObtenirTachesProches() =>
            ObtenirToutesLesTaches().Where(t => t.EstProche).ToList();

        #endregion

        #region Statistiques

        public int CompterTaches() => _context.Taches.Count();

        public int CompterTachesTerminees() => _context.Taches.Count(t => t.EstTerminee);

        public int CompterTachesEnCours() => _context.Taches.Count(t => !t.EstTerminee);

        public double CalculerPourcentageTerminees()
        {
            int total = CompterTaches();
            if (total == 0) return 0;
            return (double)CompterTachesTerminees() / total * 100;
        }

        public Dictionary<PrioriteEnum, int> ObtenirRepartitionParPriorite()
        {
            return _context.Taches
                .GroupBy(t => t.Priorite)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> ObtenirRepartitionParCategorie()
        {
            return _context.Taches
                .Include(t => t.Categorie)
                .Where(t => t.Categorie != null)
                .GroupBy(t => t.Categorie!.Nom)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> ObtenirTagsAvecFrequence()
        {
            return _context.Taches
                .Include(t => t.Tags)
                .SelectMany(t => t.Tags)
                .GroupBy(tag => tag.Nom)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        #endregion
    }
}
