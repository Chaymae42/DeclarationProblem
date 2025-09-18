using Declaration.Domain.Interfaces; // Pour les interfaces
using Declaration.Application.Common.Interfaces; // Pour IStationRepository

using Declaration.Infrastructure.Persistence; // Pour ApplicationDbContext
using Declaration.Infrastructure.Persistence.Repositories; // Pour les classes de repo
using Declaration.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore; // Pour UseSqlServer
using Microsoft.Extensions.Configuration; // Pour IConfiguration
using Microsoft.Extensions.DependencyInjection; // Pour IServiceCollection

namespace Declaration.Infrastructure
{
    public static class DependencyInjection
    {
        // C'est une méthode d'extension pour IServiceCollection
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Enregistrement du DbContext
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            // 2. Enregistrement des Repositories
            services.AddScoped<IDeclarationRepository, DeclarationRepository>();
            services.AddScoped<IPersonRepository, PersonRepository>();
            services.AddScoped<IDefectTypeRepository, DefectTypeRepository>();
            services.AddScoped<ITraceabilityHeaderRepository, TraceabilityHeaderRepository>();
            services.AddScoped<ITraceabilityDetailRepository, TraceabilityDetailRepository>();
            services.AddScoped<ILineRepository, LineRepository>();
            services.AddScoped<IMaintenanceActionRepository, MaintenanceActionRepository>();
            services.AddScoped<IProblemRepository, ProblemRepository>();
            services.AddScoped<IStationRepository, StationRepository>();
            services.AddScoped<Application.Interfaces.IProjetRepository, ProjetRepository>();
            services.AddScoped<Application.Interfaces.INotificationRepository, Persistence.NotificationRepository>();

            services.AddScoped<Application.Interfaces.INotificationPublisher, Messaging.RabbitMqPublisher>();

            return services;
        }
    }
}