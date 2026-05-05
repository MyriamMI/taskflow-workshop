using TaskFlow.Data;
using TaskFlow.Web.Models;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TaskFlow.Web.Services;

public class TacheServiceEF : ITacheService
{
    private readonly TaskFlowDbContext _db;
    public TacheServiceEF(TaskFlowDbContext db) => _db = db;

    public List<TacheModel> ObtenirTout() =>
        _db.Taches.Select(t => ToModel(t)).ToList();

    public TacheModel? ObtenirParId(int id)
    {
        var entity = _db.Taches.Find(id);
        return entity is null ? null : ToModel(entity);
    }

    public void Ajouter(TacheModel t)
    {
        _db.Taches.Add(new() { Titre = t.Titre, Description = t.Description, Priorite = t.Priorite, Statut = t.Statut, DateEcheance = t.DateEcheance });
        _db.SaveChanges();
    }

    public void Modifier(TacheModel t)
    {
        var entity = _db.Taches.Find(t.Id);
        if (entity is null) return;
        entity.Titre = t.Titre; entity.Description = t.Description;
        entity.Priorite = t.Priorite; entity.Statut = t.Statut;
        _db.SaveChanges();
    }

    public bool Supprimer(int id)
    {
        var entity = _db.Taches.Find(id);
        if (entity is null) return false;
        _db.Taches.Remove(entity);
        return _db.SaveChanges() > 0;
    }

    public List<TacheModel> Rechercher(string terme) =>
        _db.Taches.Where(t => t.Titre.Contains(terme)).Select(t => ToModel(t)).ToList();

    private static TacheModel ToModel(Data.Entities.Tache t) =>
        new() { Id = t.Id, Titre = t.Titre, Description = t.Description, Priorite = t.Priorite, Statut = t.Statut, DateEcheance = t.DateEcheance };
}