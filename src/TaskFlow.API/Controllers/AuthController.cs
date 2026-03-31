using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Models;
using TaskFlow.API.Services;

namespace TaskFlow.API.Controllers
{
    /// <summary>
    /// Controleur d'authentification
    /// Module 9 : Endpoints de connexion et d'inscription
    ///
    /// POST /api/auth/inscription  → Creer un compte
    /// POST /api/auth/connexion    → Se connecter et obtenir un token JWT
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// POST /api/auth/inscription - Creer un nouveau compte
        /// </summary>
        [HttpPost("inscription")]
        public async Task<ActionResult<AuthResponse>> Inscription([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var utilisateur = await _authService.Inscrire(model);
            if (utilisateur == null)
                return Conflict(new { message = "Nom d'utilisateur ou email deja utilise." });

            // Connecter automatiquement apres inscription
            var login = new LoginModel
            {
                NomUtilisateur = model.NomUtilisateur,
                MotDePasse = model.MotDePasse
            };

            var response = await _authService.Authentifier(login);
            return Ok(response);
        }

        /// <summary>
        /// POST /api/auth/connexion - Se connecter
        /// </summary>
        [HttpPost("connexion")]
        public async Task<ActionResult<AuthResponse>> Connexion([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _authService.Authentifier(model);
            if (response == null)
                return Unauthorized(new { message = "Nom d'utilisateur ou mot de passe incorrect." });

            return Ok(response);
        }
    }
}
