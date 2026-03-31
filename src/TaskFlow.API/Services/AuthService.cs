using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.Data;
using TaskFlow.Domain.Models;
using TaskFlow.API.Models;
using Microsoft.EntityFrameworkCore;

namespace TaskFlow.API.Services
{
    /// <summary>
    /// Service d'authentification avec JWT
    /// Module 9 : Gestion des tokens JWT et des utilisateurs
    ///
    /// IMPORTANT : Ceci est une implementation pedagogique simplifiee.
    /// En production, utilisez ASP.NET Identity pour la gestion des mots de passe.
    /// </summary>
    public class AuthService
    {
        private readonly TaskFlowDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(TaskFlowDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        /// <summary>
        /// Inscrit un nouvel utilisateur
        /// </summary>
        public async Task<Utilisateur?> Inscrire(RegisterModel model)
        {
            // Verifier si l'utilisateur existe deja
            if (await _context.Utilisateurs.AnyAsync(u => u.NomUtilisateur == model.NomUtilisateur))
                return null;

            if (await _context.Utilisateurs.AnyAsync(u => u.Email == model.Email))
                return null;

            var utilisateur = new Utilisateur
            {
                NomUtilisateur = model.NomUtilisateur,
                Email = model.Email,
                Prenom = model.Prenom,
                Nom = model.Nom,
                DateCreation = DateTime.Now,
                EstActif = true
            };

            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            return utilisateur;
        }

        /// <summary>
        /// Authentifie un utilisateur et retourne un token JWT
        /// </summary>
        public async Task<AuthResponse?> Authentifier(LoginModel model)
        {
            // Rechercher l'utilisateur (simplification pedagogique)
            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.NomUtilisateur == model.NomUtilisateur && u.EstActif);

            if (utilisateur == null)
                return null;

            // Mettre a jour la derniere connexion
            utilisateur.DerniereConnexion = DateTime.Now;
            await _context.SaveChangesAsync();

            // Generer le token JWT
            var token = GenererToken(utilisateur);

            return new AuthResponse
            {
                Token = token,
                NomUtilisateur = utilisateur.NomUtilisateur,
                NomComplet = utilisateur.NomComplet,
                Expiration = DateTime.Now.AddHours(24)
            };
        }

        /// <summary>
        /// Genere un token JWT pour un utilisateur
        /// </summary>
        private string GenererToken(Utilisateur utilisateur)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "TaskFlowSuperSecretKeyForJWT2024Workshop!";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Claims = informations stockees dans le token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
                new Claim(ClaimTypes.Name, utilisateur.NomUtilisateur),
                new Claim(ClaimTypes.Email, utilisateur.Email),
                new Claim(ClaimTypes.GivenName, utilisateur.Prenom),
                new Claim(ClaimTypes.Surname, utilisateur.Nom),
                new Claim("NomComplet", utilisateur.NomComplet)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "TaskFlowAPI",
                audience: _configuration["Jwt:Audience"] ?? "TaskFlowWeb",
                claims: claims,
                expires: DateTime.Now.AddHours(24),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
