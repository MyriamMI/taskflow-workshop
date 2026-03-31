using TaskFlow.Services;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Web
{
    /// <summary>
    /// Point d'entree de l'application Blazor Server TaskFlow
    /// Module 6 : Injection de Dependances
    ///
    /// Concepts DI demontres :
    /// - Singleton : une seule instance pour toute l'application
    /// - Scoped : une instance par requete/connexion SignalR
    /// - Transient : une nouvelle instance a chaque injection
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
            // INJECTION DE DEPENDANCES (Module 6)
            // ========================================

            // Singleton : une seule instance partagee par tous les utilisateurs
            // Ideal pour les services qui gardent un etat en memoire (comme notre liste de taches)
            builder.Services.AddSingleton<ITacheService, GestionnaireTaches>();

            // Singleton aussi pour l'export car il n'a pas d'etat
            builder.Services.AddSingleton<IExportService, ExportService>();

            // Note pedagogique :
            // - AddSingleton<IService, Implementation>() : 1 instance pour toute l'app
            // - AddScoped<IService, Implementation>()    : 1 instance par circuit SignalR
            // - AddTransient<IService, Implementation>() : 1 nouvelle instance a chaque injection

            var app = builder.Build();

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
