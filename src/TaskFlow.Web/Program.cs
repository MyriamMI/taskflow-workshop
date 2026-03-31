using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Services;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Web
{
    /// <summary>
    /// Point d'entree de l'application Blazor Server TaskFlow
    /// Module 7 : Entity Framework Core et SQLite
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Ajouter les services Razor Components (Blazor Server)
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // ========================================
            // ENTITY FRAMEWORK CORE (Module 7)
            // ========================================

            // Enregistrer le DbContext avec SQLite
            builder.Services.AddDbContext<TaskFlowDbContext>(options =>
                options.UseSqlite("Data Source=taskflow.db"));

            // ========================================
            // INJECTION DE DEPENDANCES
            // ========================================

            // Utiliser l'implementation EF Core au lieu de l'implementation en memoire
            // Avant (Module 6) : builder.Services.AddSingleton<ITacheService, GestionnaireTaches>();
            // Apres (Module 7) : on utilise TacheServiceEF qui persiste en SQLite
            builder.Services.AddScoped<ITacheService, TacheServiceEF>();
            builder.Services.AddSingleton<IExportService, ExportService>();

            var app = builder.Build();

            // Creer/migrer la base de donnees au demarrage
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
                db.Database.EnsureCreated();
            }

            // Configuration du pipeline HTTP
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            // Mapper les composants Razor avec interactivite Server
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
