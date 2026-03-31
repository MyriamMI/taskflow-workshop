using System.ComponentModel.DataAnnotations;

namespace TaskFlow.API.Models
{
    /// <summary>
    /// Modele pour la requete de connexion
    /// </summary>
    public class LoginModel
    {
        [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire")]
        public string NomUtilisateur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        public string MotDePasse { get; set; } = string.Empty;
    }

    /// <summary>
    /// Modele pour la requete d'inscription
    /// </summary>
    public class RegisterModel
    {
        [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire")]
        [StringLength(50, MinimumLength = 3)]
        public string NomUtilisateur { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prenom est obligatoire")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caracteres")]
        public string MotDePasse { get; set; } = string.Empty;
    }

    /// <summary>
    /// Reponse d'authentification contenant le token JWT
    /// </summary>
    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public string NomUtilisateur { get; set; } = string.Empty;
        public string NomComplet { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}
