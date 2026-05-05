namespace TaskFlow.Data.Entities;

public class Tache
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priorite { get; set; } = "Moyenne";
    public string Statut { get; set; } = "A faire";
    public DateTime DateCreation { get; set; } = DateTime.Now;
    public DateTime? DateEcheance { get; set; }
}