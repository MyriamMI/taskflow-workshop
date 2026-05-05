namespace TaskFlow.API.DTOs;

public class TacheDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priorite { get; set; } = "Moyenne";
    public string Statut { get; set; } = "A faire";
    public DateTime? DateEcheance { get; set; }
}

public class CreerTacheDto
{
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priorite { get; set; } = "Moyenne";
    public DateTime? DateEcheance { get; set; }
}