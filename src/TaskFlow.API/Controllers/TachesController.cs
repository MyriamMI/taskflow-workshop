using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Enums;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.API.Controllers
{
    /// <summary>
    /// Controleur API REST pour la gestion des taches
    /// Module 8 : Demontre les conventions REST (GET, POST, PUT, DELETE)
    ///
    /// Routes :
    /// GET    /api/taches          → Liste toutes les taches
    /// GET    /api/taches/{id}     → Obtient une tache par ID
    /// POST   /api/taches          → Cree une nouvelle tache
    /// PUT    /api/taches/{id}     → Met a jour une tache
    /// DELETE /api/taches/{id}     → Supprime une tache
    /// POST   /api/taches/{id}/terminer   → Marque comme terminee
    /// POST   /api/taches/{id}/reouvrir   → Reouvre une tache
    /// GET    /api/taches/statistiques     → Statistiques globales
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Module 9 : Proteger toutes les routes par authentification JWT
    public class TachesController : ControllerBase
    {
        private readonly ITacheService _tacheService;

        public TachesController(ITacheService tacheService)
        {
            _tacheService = tacheService;
        }

        /// <summary>
        /// GET /api/taches - Obtenir toutes les taches
        /// Supporte le filtrage par statut, priorite et recherche
        /// </summary>
        [HttpGet]
        public ActionResult<List<Tache>> GetTaches(
            [FromQuery] string? recherche = null,
            [FromQuery] string? statut = null,
            [FromQuery] PrioriteEnum? priorite = null)
        {
            var taches = _tacheService.ObtenirToutesLesTaches();

            // Filtre par recherche
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                taches = taches.Where(t =>
                    t.Titre.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                    (t.Description?.Contains(recherche, StringComparison.OrdinalIgnoreCase) ?? false)
                ).ToList();
            }

            // Filtre par statut
            if (!string.IsNullOrWhiteSpace(statut))
            {
                taches = statut.ToLower() switch
                {
                    "terminees" => taches.Where(t => t.EstTerminee).ToList(),
                    "encours" => taches.Where(t => !t.EstTerminee).ToList(),
                    "retard" => taches.Where(t => t.EstEnRetard).ToList(),
                    _ => taches
                };
            }

            // Filtre par priorite
            if (priorite.HasValue)
            {
                taches = taches.Where(t => t.Priorite == priorite.Value).ToList();
            }

            return Ok(taches);
        }

        /// <summary>
        /// GET /api/taches/{id} - Obtenir une tache par son ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Tache> GetTache(int id)
        {
            var tache = _tacheService.ObtenirTacheParId(id);
            if (tache == null)
                return NotFound(new { message = $"Tache avec l'ID {id} introuvable." });

            return Ok(tache);
        }

        /// <summary>
        /// POST /api/taches - Creer une nouvelle tache
        /// </summary>
        [HttpPost]
        public ActionResult<Tache> CreateTache([FromBody] Tache tache)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var nouvelleTache = _tacheService.AjouterTache(tache);
            return CreatedAtAction(nameof(GetTache), new { id = nouvelleTache.Id }, nouvelleTache);
        }

        /// <summary>
        /// PUT /api/taches/{id} - Mettre a jour une tache existante
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult UpdateTache(int id, [FromBody] Tache tache)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != tache.Id)
                return BadRequest(new { message = "L'ID de la tache ne correspond pas." });

            var succes = _tacheService.MettreAJourTache(tache);
            if (!succes)
                return NotFound(new { message = $"Tache avec l'ID {id} introuvable." });

            return NoContent();
        }

        /// <summary>
        /// DELETE /api/taches/{id} - Supprimer une tache
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult DeleteTache(int id)
        {
            var succes = _tacheService.SupprimerTache(id);
            if (!succes)
                return NotFound(new { message = $"Tache avec l'ID {id} introuvable." });

            return NoContent();
        }

        /// <summary>
        /// POST /api/taches/{id}/terminer - Marquer une tache comme terminee
        /// </summary>
        [HttpPost("{id}/terminer")]
        public ActionResult TerminerTache(int id)
        {
            var succes = _tacheService.TerminerTache(id);
            if (!succes)
                return NotFound(new { message = $"Tache avec l'ID {id} introuvable." });

            return Ok(new { message = "Tache marquee comme terminee." });
        }

        /// <summary>
        /// POST /api/taches/{id}/reouvrir - Reouvrir une tache terminee
        /// </summary>
        [HttpPost("{id}/reouvrir")]
        public ActionResult ReouvrirTache(int id)
        {
            var succes = _tacheService.ReouvrirTache(id);
            if (!succes)
                return NotFound(new { message = $"Tache avec l'ID {id} introuvable." });

            return Ok(new { message = "Tache reouverte." });
        }

        /// <summary>
        /// GET /api/taches/statistiques - Obtenir les statistiques globales
        /// </summary>
        [HttpGet("statistiques")]
        [AllowAnonymous] // Les stats sont publiques
        public ActionResult GetStatistiques()
        {
            var stats = new
            {
                Total = _tacheService.CompterTaches(),
                Terminees = _tacheService.CompterTachesTerminees(),
                EnCours = _tacheService.CompterTachesEnCours(),
                PourcentageTerminees = _tacheService.CalculerPourcentageTerminees(),
                ParPriorite = _tacheService.ObtenirRepartitionParPriorite()
                    .ToDictionary(kvp => kvp.Key.ToString(), kvp => kvp.Value),
                ParCategorie = _tacheService.ObtenirRepartitionParCategorie(),
                Tags = _tacheService.ObtenirTagsAvecFrequence()
            };

            return Ok(stats);
        }
    }
}
