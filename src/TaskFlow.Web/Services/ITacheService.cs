using TaskFlow.Web.Models;

namespace TaskFlow.Web.Services;

public interface ITacheService
{
    List<TacheModel> ObtenirTout();
    TacheModel? ObtenirParId(int id);
    void Ajouter(TacheModel tache);
    void Modifier(TacheModel tache);
    bool Supprimer(int id);
    List<TacheModel> Rechercher(string terme);
}