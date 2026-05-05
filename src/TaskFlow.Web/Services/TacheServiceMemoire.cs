using TaskFlow.Web.Models;

namespace TaskFlow.Web.Services;

public class TacheServiceMemoire : ITacheService
{
    private readonly List<TacheModel> _taches = new()
    {
        new() { Id = 1, Titre = "Configurer le projet", Priorite = "Haute", Statut = "Terminee" },
        new() { Id = 2, Titre = "Creer les composants", Priorite = "Critique", Statut = "En cours" },
        new() { Id = 3, Titre = "Ecrire les tests", Priorite = "Moyenne", Statut = "A faire" }
    };
    private int _prochainId = 4;

    public List<TacheModel> ObtenirTout() => _taches.ToList();
    public TacheModel? ObtenirParId(int id) => _taches.FirstOrDefault(t => t.Id == id);
    public void Ajouter(TacheModel t) { t.Id = _prochainId++; _taches.Add(t); }
    public void Modifier(TacheModel t)
    {
        var existante = ObtenirParId(t.Id);
        if (existante is null) return;
        existante.Titre = t.Titre;
        existante.Priorite = t.Priorite;
        existante.Statut = t.Statut;
        existante.Description = t.Description;
    }
    public bool Supprimer(int id) => _taches.RemoveAll(t => t.Id == id) > 0;
    public List<TacheModel> Rechercher(string terme) =>
        _taches.Where(t => t.Titre.Contains(terme, StringComparison.OrdinalIgnoreCase)).ToList();
}