using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.API
{
    /// <summary>
    /// Point d'entree de l'API REST TaskFlow
    /// Module 8 : API REST avec ASP.NET Core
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

            // Injection de dependances
            builder.Services.AddScoped<ITacheService, TacheServiceEF>();

            // CORS pour permettre les appels depuis le frontend Blazor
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

            // Creer la base de donnees
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
                db.Database.EnsureCreated();
            }

            // Swagger en developpement
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowBlazor");
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
