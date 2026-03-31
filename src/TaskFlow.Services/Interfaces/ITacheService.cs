using System.Collections.Generic;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Services.Interfaces
{
    /// <summary>
    /// Interface pour le service de gestion des taches
    /// Permet l'injection de dependances et facilite les tests unitaires
    /// </summary>
    public interface ITacheService
    {
        // CRUD
        Tache AjouterTache(Tache tache);
        List<Tache> ObtenirToutesLesTaches();
        Tache? ObtenirTacheParId(int id);
        bool MettreAJourTache(Tache tache);
        bool SupprimerTache(int id);
        bool TerminerTache(int id);
        bool ReouvrirTache(int id);

        // Recherche
        List<Tache> RechercherParTitre(string recherche);
        List<Tache> FiltrerParCategorie(string nomCategorie);
        List<Tache> FiltrerParPriorite(PrioriteEnum priorite);
        List<Tache> FiltrerParTag(string nomTag);
        List<Tache> ObtenirTachesTerminees();
        List<Tache> ObtenirTachesEnCours();
        List<Tache> ObtenirTachesEnRetard();
        List<Tache> ObtenirTachesProches();

        // Statistiques
        int CompterTaches();
        int CompterTachesTerminees();
        int CompterTachesEnCours();
        double CalculerPourcentageTerminees();
        Dictionary<PrioriteEnum, int> ObtenirRepartitionParPriorite();
        Dictionary<string, int> ObtenirRepartitionParCategorie();
        Dictionary<string, int> ObtenirTagsAvecFrequence();
    }
}
