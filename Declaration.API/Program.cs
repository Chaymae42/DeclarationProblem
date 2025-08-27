using Declaration.Application;
using Declaration.Application.Features.Persons.Commands.CreatePerson;
using Declaration.Infrastructure;
using Declaration.Infrastructure.Configuration;
using Declaration.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


var builder = WebApplication.CreateBuilder(args);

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
        // Note: AllowCredentials() ne peut pas être utilisé avec AllowAnyOrigin()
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

app.Run();