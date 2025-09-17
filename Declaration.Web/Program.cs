using Declaration.Web.ApiClient;
using Declaration.Web.Components;
using Declaration.Web.Services;
using Serilog;
using Radzen;

// Configuration Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Seq("http://localhost:5341")
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Utiliser Serilog comme logger principal
builder.Host.UseSerilog();

// Services Blazor Web App (.NET 8/9)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Services Radzen - Configuration complète
builder.Services.AddScoped<Radzen.DialogService>();
builder.Services.AddScoped<Radzen.NotificationService>();
builder.Services.AddScoped<Radzen.TooltipService>();
builder.Services.AddScoped<Radzen.ContextMenuService>();

// SignalR (si vous l'utilisez)
builder.Services.AddSignalR();

// Configuration API
var apiBase = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:5241";

// HttpClient avec gestion SSL pour le d�veloppement
builder.Services.AddHttpClient("Api", c =>
{
    c.BaseAddress = new Uri(apiBase);
    c.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();
    if (builder.Environment.IsDevelopment())
    {
        // Ignore les erreurs SSL en d�veloppement
        handler.ServerCertificateCustomValidationCallback =
            (message, cert, chain, errors) => true;
    }
    return handler;
});

// Client API g�n�r� par NSwag
builder.Services.AddScoped<ApiClient>(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient("Api");
    return new ApiClient(apiBase, httpClient);
});

// Service de session administrateur
builder.Services.AddSingleton<IAdminSessionService, AdminSessionService>();

// Service d'authentification simple
builder.Services.AddScoped<SimpleAuthService>();

// Enregistrer le composant AuthGuard
builder.Services.AddScoped<Declaration.Web.Components.AuthGuard>();

// Services de notification
builder.Services.AddScoped<Declaration.Application.Interfaces.INotificationBroadcaster, Declaration.Web.Services.SignalRBroadcaster>();

builder.Services.AddRadzenComponents();

var app = builder.Build();

// Pipeline de d�veloppement
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();

// SignalR Hub (d�commentez si vous l'utilisez)
app.MapHub<Declaration.Web.Hubs.NotificationHub>("/hubs/notifications");

// Blazor Web App (.NET 8/9)
app.MapStaticAssets();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

try
{
    Log.Information("Démarrage de l'application Declaration.Web");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "L'application s'est arrêtée de manière inattendue");
}
finally
{
    Log.CloseAndFlush();
}