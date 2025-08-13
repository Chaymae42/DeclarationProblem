using Declaration.Application.Common.Behaviors;
using Declaration.Application.Features.Traceability.Common;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Declaration.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // Ajoute tous les Validators
        services.AddValidatorsFromAssembly(assembly);

        // Active le pipeline de validation
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddScoped<ITraceabilityService, TraceabilityService>();

        return services;
    }
}
