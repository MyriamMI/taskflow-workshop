using System.Net.Http.Json;
using TaskFlow.Domain.Models;
using TaskFlow.Domain.Enums;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Web.Services
{
    /// <summary>
    /// Implementation de ITacheService utilisant HttpClient pour appeler l'API REST
    /// Module 8 : Demontre comment le frontend Blazor communique avec l'API
    ///
    /// Note pedagogique :
    /// Cette implementation peut remplacer TacheServiceEF dans Program.cs
    /// pour connecter le frontend a l'API au lieu d'acceder directement a la DB
    /// </summary>
    public class TacheServiceHttp : ITacheService
    {
        private readonly HttpClient _httpClient;

        public TacheServiceHttp(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Tache AjouterTache(Tache tache)
        {
            var response = _httpClient.PostAsJsonAsync("api/taches", tache).Result;
            response.EnsureSuccessStatusCode();
            return response.Content.ReadFromJsonAsync<Tache>().Result!;
        }

        public List<Tache> ObtenirToutesLesTaches()
        {
            return _httpClient.GetFromJsonAsync<List<Tache>>("api/taches").Result ?? new();
        }

        public Tache? ObtenirTacheParId(int id)
        {
            try
            {
                return _httpClient.GetFromJsonAsync<Tache>($"api/taches/{id}").Result;
            }
            catch
            {
                return null;
            }
        }

        public bool MettreAJourTache(Tache tache)
        {
            var response = _httpClient.PutAsJsonAsync($"api/taches/{tache.Id}", tache).Result;
            return response.IsSuccessStatusCode;
        }

        public bool SupprimerTache(int id)
        {
            var response = _httpClient.DeleteAsync($"api/taches/{id}").Result;
            return response.IsSuccessStatusCode;
        }

        public bool TerminerTache(int id)
        {
            var response = _httpClient.PostAsync($"api/taches/{id}/terminer", null).Result;
            return response.IsSuccessStatusCode;
        }

        public bool ReouvrirTache(int id)
        {
            var response = _httpClient.PostAsync($"api/taches/{id}/reouvrir", null).Result;
            return response.IsSuccessStatusCode;
        }

        public List<Tache> RechercherParTitre(string recherche)
        {
            return _httpClient.GetFromJsonAsync<List<Tache>>($"api/taches?recherche={recherche}").Result ?? new();
        }

        public List<Tache> FiltrerParCategorie(string nomCategorie)
        {
            return ObtenirToutesLesTaches().Where(t => t.Categorie?.Nom == nomCategorie).ToList();
        }

        public List<Tache> FiltrerParPriorite(PrioriteEnum priorite)
        {
            return _httpClient.GetFromJsonAsync<List<Tache>>($"api/taches?priorite={priorite}").Result ?? new();
        }

        public List<Tache> FiltrerParTag(string nomTag)
        {
            return ObtenirToutesLesTaches().Where(t => t.PossedeTag(nomTag)).ToList();
        }

        public List<Tache> ObtenirTachesTerminees() =>
            ObtenirToutesLesTaches().Where(t => t.EstTerminee).ToList();

        public List<Tache> ObtenirTachesEnCours() =>
            ObtenirToutesLesTaches().Where(t => !t.EstTerminee).ToList();

        public List<Tache> ObtenirTachesEnRetard() =>
            ObtenirToutesLesTaches().Where(t => t.EstEnRetard).ToList();

        public List<Tache> ObtenirTachesProches() =>
            ObtenirToutesLesTaches().Where(t => t.EstProche).ToList();

        public int CompterTaches() => ObtenirToutesLesTaches().Count;
        public int CompterTachesTerminees() => ObtenirTachesTerminees().Count;
        public int CompterTachesEnCours() => ObtenirTachesEnCours().Count;

        public double CalculerPourcentageTerminees()
        {
            int total = CompterTaches();
            return total == 0 ? 0 : (double)CompterTachesTerminees() / total * 100;
        }

        public Dictionary<PrioriteEnum, int> ObtenirRepartitionParPriorite()
        {
            return ObtenirToutesLesTaches().GroupBy(t => t.Priorite)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> ObtenirRepartitionParCategorie()
        {
            return ObtenirToutesLesTaches()
                .Where(t => t.Categorie != null)
                .GroupBy(t => t.Categorie!.Nom)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> ObtenirTagsAvecFrequence()
        {
            return ObtenirToutesLesTaches()
                .SelectMany(t => t.Tags)
                .GroupBy(tag => tag.Nom)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
