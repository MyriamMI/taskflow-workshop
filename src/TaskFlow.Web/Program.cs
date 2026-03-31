using TaskFlow.Services;

namespace TaskFlow.Web
{
    /// <summary>
    /// Point d'entrée de l'application Blazor Server TaskFlow
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Ajouter les services Razor Components (Blazor Server)
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // Enregistrer nos services métier
            builder.Services.AddSingleton<GestionnaireTaches>();
            builder.Services.AddSingleton<ExportService>();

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

            // Mapper les composants Razor avec interactivité Server
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
