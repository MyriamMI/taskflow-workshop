# Module 9 : Authentification - Feuillet d'exercices

## Preparation

```bash
git checkout starter/module-09
git checkout -b mon-travail/module-09
```

> **Point de depart** : L'API REST fonctionne (module 8). On va ajouter l'authentification JWT pour securiser les endpoints.

---

## Exercice 1 : Configurer JWT dans Program.cs

**Objectif** : Ajouter le middleware d'authentification JWT Bearer.

### Etape 1 : Installer le package JWT

```bash
dotnet add src/TaskFlow.API/ package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.11
```

### Etape 2 : Modifier `src/TaskFlow.API/Program.cs`

Ajouter apres les services existants :

```csharp
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

// ... (apres AddSwaggerGen et avant builder.Build())

// Service d'authentification
builder.Services.AddScoped<AuthService>();

// Configuration JWT
var jwtKey = builder.Configuration["Jwt:Key"] ?? "TaskFlowSuperSecretKeyForJWT2024Workshop!";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "TaskFlowAPI",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "TaskFlowWeb",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();
```

### Etape 3 : Ajouter les middlewares dans le pipeline (apres `app.UseCors`)

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

### Etape 4 : Creer un utilisateur de demo au demarrage

Ajouter apres `db.Database.EnsureCreated();` :

```csharp
if (!db.Utilisateurs.Any())
{
    db.Utilisateurs.Add(new TaskFlow.Domain.Models.Utilisateur
    {
        NomUtilisateur = "demo",
        Prenom = "Utilisateur",
        Nom = "Demo",
        Email = "demo@taskflow.local",
        DateCreation = DateTime.Now,
        EstActif = true
    });
    db.SaveChanges();
}
```

**Resultat attendu** : `dotnet build src/TaskFlow.API/` compile sans erreur.

---

## Exercice 2 : Creer AuthService

**Objectif** : Service de generation de tokens JWT et gestion des utilisateurs.

### Etape 1 : Creer les modeles `src/TaskFlow.API/Models/LoginModel.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.API.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire")]
        public string NomUtilisateur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        public string MotDePasse { get; set; } = string.Empty;
    }

    public class RegisterModel
    {
        [Required] [StringLength(50, MinimumLength = 3)]
        public string NomUtilisateur { get; set; } = string.Empty;

        [Required] [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required] [StringLength(100, MinimumLength = 6)]
        public string MotDePasse { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public string NomUtilisateur { get; set; } = string.Empty;
        public string NomComplet { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}
```

### Etape 2 : Creer `src/TaskFlow.API/Services/AuthService.cs`

```csharp
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Domain.Models;
using TaskFlow.API.Models;

namespace TaskFlow.API.Services
{
    public class AuthService
    {
        private readonly TaskFlowDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(TaskFlowDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Utilisateur?> Inscrire(RegisterModel model)
        {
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

        public async Task<AuthResponse?> Authentifier(LoginModel model)
        {
            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.NomUtilisateur == model.NomUtilisateur && u.EstActif);
            if (utilisateur == null) return null;

            utilisateur.DerniereConnexion = DateTime.Now;
            await _context.SaveChangesAsync();

            var token = GenererToken(utilisateur);
            return new AuthResponse
            {
                Token = token,
                NomUtilisateur = utilisateur.NomUtilisateur,
                NomComplet = utilisateur.NomComplet,
                Expiration = DateTime.Now.AddHours(24)
            };
        }

        private string GenererToken(Utilisateur utilisateur)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "TaskFlowSuperSecretKeyForJWT2024Workshop!";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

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
```

**Resultat attendu** : Compilation OK. Le service genere des tokens JWT valides 24h.

---

## Exercice 3 : Creer AuthController

**Objectif** : Exposer les endpoints de connexion et d'inscription.

### Etape 1 : Creer `src/TaskFlow.API/Controllers/AuthController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Models;
using TaskFlow.API.Services;

namespace TaskFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // POST /api/auth/inscription
        [HttpPost("inscription")]
        public async Task<ActionResult<AuthResponse>> Inscription([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var utilisateur = await _authService.Inscrire(model);
            if (utilisateur == null)
                return Conflict(new { message = "Nom d'utilisateur ou email deja utilise." });

            var response = await _authService.Authentifier(new LoginModel
            {
                NomUtilisateur = model.NomUtilisateur,
                MotDePasse = model.MotDePasse
            });

            return Ok(response);
        }

        // POST /api/auth/connexion
        [HttpPost("connexion")]
        public async Task<ActionResult<AuthResponse>> Connexion([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var response = await _authService.Authentifier(model);
            if (response == null)
                return Unauthorized(new { message = "Nom d'utilisateur ou mot de passe incorrect." });

            return Ok(response);
        }
    }
}
```

**Resultat attendu** : Compilation OK.

---

## Exercice 4 : Proteger TachesController avec [Authorize]

**Objectif** : Les endpoints de taches necessitent un token JWT valide.

### Etape 1 : Modifier `src/TaskFlow.API/Controllers/TachesController.cs`

Ajouter l'attribut `[Authorize]` sur la classe :

```csharp
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
[Authorize]  // Ajouter cette ligne
public class TachesController : ControllerBase
```

### Etape 2 : Tester avec Swagger

```bash
dotnet run --project src/TaskFlow.API/
```

1. **GET** `/api/taches` -- Doit retourner **401 Unauthorized**
2. **POST** `/api/auth/connexion` avec `{"nomUtilisateur": "demo", "motDePasse": "test"}` -- Retourne un token
3. Dans Swagger, cliquer "Authorize", entrer `Bearer {votre-token}`
4. **GET** `/api/taches` -- Doit retourner **200 OK** avec les taches

**Resultat attendu** : Les endpoints taches sont proteges, les endpoints auth restent publics.

---

## Exercice 5 : Creer les pages Connexion et Inscription dans Blazor

**Objectif** : Interface utilisateur pour l'authentification.

### Etape 1 : Creer `src/TaskFlow.Web/Pages/Connexion.razor`

```razor
@page "/connexion"
@rendermode InteractiveServer

<PageTitle>TaskFlow Pro - Connexion</PageTitle>

<h1>Connexion</h1>

<div class="row justify-content-center">
    <div class="col-md-6">
        <div class="card p-4">
            <h2>Se connecter</h2>

            @if (erreur != null)
            {
                <div class="alert alert-danger">@erreur</div>
            }

            <div class="mb-3">
                <label for="username" class="form-label">Nom d'utilisateur</label>
                <input type="text" id="username" class="form-control"
                       @bind="nomUtilisateur" placeholder="Entrez votre nom d'utilisateur" />
            </div>

            <div class="mb-3">
                <label for="password" class="form-label">Mot de passe</label>
                <input type="password" id="password" class="form-control"
                       @bind="motDePasse" placeholder="Entrez votre mot de passe" />
            </div>

            <button class="btn btn-primary" @onclick="SeConnecter" disabled="@enChargement">
                @(enChargement ? "Connexion en cours..." : "Se connecter")
            </button>

            <p class="mt-3">Pas encore de compte ? <a href="inscription">S'inscrire</a></p>

            <div class="alert alert-info mt-3">
                <strong>Compte de demonstration :</strong><br />
                Utilisateur : <code>demo</code> / Mot de passe : <code>(n'importe lequel)</code>
            </div>
        </div>
    </div>
</div>

@code {
    private string nomUtilisateur = "";
    private string motDePasse = "";
    private string? erreur;
    private bool enChargement;

    private async Task SeConnecter()
    {
        erreur = null;
        enChargement = true;

        if (string.IsNullOrWhiteSpace(nomUtilisateur) || string.IsNullOrWhiteSpace(motDePasse))
        {
            erreur = "Veuillez remplir tous les champs.";
            enChargement = false;
            return;
        }

        // Simulation (en production : appel API avec HttpClient)
        await Task.Delay(500);
        enChargement = false;
    }
}
```

### Etape 2 : Creer `src/TaskFlow.Web/Pages/Inscription.razor`

```razor
@page "/inscription"
@rendermode InteractiveServer

<PageTitle>TaskFlow Pro - Inscription</PageTitle>

<h1>Inscription</h1>

<div class="row justify-content-center">
    <div class="col-md-6">
        <div class="card p-4">
            <h2>Creer un compte</h2>

            @if (erreur != null)
            {
                <div class="alert alert-danger">@erreur</div>
            }
            @if (succes != null)
            {
                <div class="alert alert-success">@succes</div>
            }

            <div class="row mb-3">
                <div class="col">
                    <label class="form-label">Prenom</label>
                    <input type="text" class="form-control" @bind="prenom" />
                </div>
                <div class="col">
                    <label class="form-label">Nom</label>
                    <input type="text" class="form-control" @bind="nom" />
                </div>
            </div>

            <div class="mb-3">
                <label class="form-label">Nom d'utilisateur</label>
                <input type="text" class="form-control" @bind="nomUtilisateur" />
            </div>

            <div class="mb-3">
                <label class="form-label">Email</label>
                <input type="email" class="form-control" @bind="email" />
            </div>

            <div class="mb-3">
                <label class="form-label">Mot de passe</label>
                <input type="password" class="form-control" @bind="motDePasse"
                       placeholder="6 caracteres minimum" />
            </div>

            <button class="btn btn-primary" @onclick="Inscrire" disabled="@enChargement">
                @(enChargement ? "Inscription en cours..." : "Creer mon compte")
            </button>

            <p class="mt-3">Deja un compte ? <a href="connexion">Se connecter</a></p>
        </div>
    </div>
</div>

@code {
    private string prenom = "", nom = "", nomUtilisateur = "", email = "", motDePasse = "";
    private string? erreur, succes;
    private bool enChargement;

    private async Task Inscrire()
    {
        erreur = null; succes = null; enChargement = true;

        if (string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(nom) ||
            string.IsNullOrWhiteSpace(nomUtilisateur) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(motDePasse))
        {
            erreur = "Veuillez remplir tous les champs.";
            enChargement = false;
            return;
        }

        if (motDePasse.Length < 6)
        {
            erreur = "Le mot de passe doit contenir au moins 6 caracteres.";
            enChargement = false;
            return;
        }

        await Task.Delay(500);
        succes = $"Compte cree pour {prenom} {nom} !";
        enChargement = false;
    }
}
```

**Resultat attendu** : Les pages `/connexion` et `/inscription` s'affichent avec des formulaires fonctionnels.

---

## Verification

Comparer votre travail avec la solution :

```bash
git diff module/09-authentification -- src/
```

Points cles a verifier :
- JWT Bearer configure dans `Program.cs`
- `AuthService` genere des tokens avec claims
- `AuthController` expose `/api/auth/connexion` et `/api/auth/inscription`
- `[Authorize]` sur `TachesController`
- Pages `Connexion.razor` et `Inscription.razor` creees
