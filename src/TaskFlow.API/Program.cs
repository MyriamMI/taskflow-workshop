using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.API.Services;
using TaskFlow.Data;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.API
{
    /// <summary>
    /// Point d'entree de l'API REST TaskFlow
    /// Module 9 : Authentification JWT ajoutee
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Ajouter les services
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Entity Framework Core avec SQLite
            builder.Services.AddDbContext<TaskFlowDbContext>(options =>
                options.UseSqlite("Data Source=taskflow-api.db"));

            // Services metier
            builder.Services.AddScoped<ITacheService, TacheServiceEF>();
            builder.Services.AddScoped<AuthService>();

            // ========================================
            // AUTHENTIFICATION JWT (Module 9)
            // ========================================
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

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowBlazor", policy =>
                {
                    policy.WithOrigins("https://localhost:5001", "http://localhost:5000")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Creer la base de donnees et un utilisateur de demo
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
                db.Database.EnsureCreated();

                // Creer un utilisateur de demonstration si aucun n'existe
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
            }

            // Swagger en developpement
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowBlazor");
            app.UseAuthentication(); // Module 9 : Activer l'authentification
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
