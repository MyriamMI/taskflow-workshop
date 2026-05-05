using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Web.Models;

public class TacheModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre est obligatoire")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Entre 3 et 100 caracteres")]
    public string Titre { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Maximum 500 caracteres")]
    public string? Description { get; set; }

    [Required]
    public string Priorite { get; set; } = "Moyenne";

    [Required]
    public string Statut { get; set; } = "A faire";

    public DateTime? DateEcheance { get; set; }
}