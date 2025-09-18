using Declaration.Application;
using Declaration.Application.Features.Persons.Commands.CreatePerson;
using Declaration.Infrastructure;
using Declaration.Infrastructure.Configuration;
using Declaration.Infrastructure.Persistence;
using Declaration.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Serilog;

// Configuration Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Seq("http://localhost:5341")
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Utiliser Serilog comme logger principal
builder.Host.UseSerilog();

// Services de base
builder.Services.AddControllers()
.AddJsonOptions(o =>
 {
     o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
 });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApiDocument();

// Services de l'application
builder.Services.AddApplication();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Configuration RabbitMQ
builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMqSettings"));

// Services pour RabbitMQ Consumer
builder.Services.AddScoped<Declaration.Application.Interfaces.INotificationBroadcaster, Declaration.Infrastructure.Services.NotificationBroadcaster>();
builder.Services.AddScoped<Declaration.Application.Interfaces.INotificationService, Declaration.Application.Services.NotificationService>();

// Consumer RabbitMQ comme service hébergé
builder.Services.AddHostedService<Declaration.Infrastructure.Messaging.RabbitMqConsumer>();

// DbContext avec SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreatePersonCommand).Assembly));

// CORS - Configuration pour développement
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()  // En développement, autorise toutes les origines
            .AllowAnyHeader()
            .AllowAnyMethod();
        // Note: AllowCredentials() ne peut pas être utilisée avec AllowAnyOrigin()
    });
});


var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

// IMPORTANT: CORS avant Authorization et Controllers
app.UseCors();

app.UseAuthentication(); // Si vous utilisez l'auth
app.UseAuthorization();

app.MapControllers();

// 🌱 SEEDER AUTOMATIQUE - Ajout de données de test
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    try
    {
        // Vérifier si des données existent déjà
        if (!context.Persons.Any())
        {
            Console.WriteLine("🌱 SEEDER: Ajout de données de test...");
            
            // Ajouter des personnes de test
            var persons = new List<Person>
            {
                new Person { FullName = "Jean Dupont", IsDisabled = false },
                new Person { FullName = "Marie Martin", IsDisabled = false },
                new Person { FullName = "Pierre Durand", IsDisabled = false }
            };
            context.Persons.AddRange(persons);
            
            // Ajouter des lignes de test
            var lines = new List<Line>
            {
                new Line { NameLine = "Ligne 1", TeamLeader = "Michel Dubois", Customer = "Client A", IsDisabled = false },
                new Line { NameLine = "Ligne 2", TeamLeader = "Sophie Martin", Customer = "Client B", IsDisabled = false },
                new Line { NameLine = "Ligne 3", TeamLeader = "Pierre Durand", Customer = "Client C", IsDisabled = false }
            };
            context.Lines.AddRange(lines);
            
            // Ajouter des problèmes de test
            var problems = new List<Problem>
            {
                new Problem { NameProb = "Panne mécanique", IsDisabled = false },
                new Problem { NameProb = "Problème électrique", IsDisabled = false },
                new Problem { NameProb = "Défaut qualité", IsDisabled = false }
            };
            context.Problems.AddRange(problems);
            
            // Ajouter des stations de test
            var stations = new List<Station>
            {
                new Station { Name = "Station 1 - Production", IsDisabled = false },
                new Station { Name = "Station 2 - Assemblage", IsDisabled = false },
                new Station { Name = "Station 3 - Test", IsDisabled = false }
            };
            context.Stations.AddRange(stations);
            
            // Sauvegarder toutes les données
            await context.SaveChangesAsync();
            Console.WriteLine("✅ SEEDER: Données de test ajoutées avec succès !");
            Console.WriteLine($"   - {persons.Count} personnes créées (IDs: {string.Join(", ", persons.Select(p => p.Id))})");
            Console.WriteLine($"   - {lines.Count} lignes créées (IDs: {string.Join(", ", lines.Select(l => l.Id))})");
            Console.WriteLine($"   - {problems.Count} problèmes créés (IDs: {string.Join(", ", problems.Select(p => p.Id))})");
            Console.WriteLine($"   - {stations.Count} stations créées (IDs: {string.Join(", ", stations.Select(s => s.Id))})");
        }
        else
        {
            Console.WriteLine("ℹ️ SEEDER: Des données existent déjà, pas de seeder nécessaire.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ SEEDER: Erreur lors de l'ajout des données de test: {ex.Message}");
    }
}

try
{
    Log.Information("Démarrage de l'API Declaration.API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "L'API s'est arrêtée de manière inattendue");
}
finally
{
    Log.CloseAndFlush();
}