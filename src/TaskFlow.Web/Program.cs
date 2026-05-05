using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web;
using TaskFlow.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<TaskFlowDbContext>(options =>
    options.UseSqlite("Data Source=taskflow.db"));

builder.Services.AddScoped<TaskFlow.Web.Services.ITacheService, TacheServiceEF>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();