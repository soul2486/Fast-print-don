using ImpressionsEcole.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace ImpressionsEcole.Application;

public static class DependencyInjection
{
    /// <summary>Enregistre le dispatcher et tous les handlers de l'assembly par réflexion.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDispatcher, Dispatcher>();

        var handlers = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false })
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType &&
                            (i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>) ||
                             i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>)))
                .Select(i => (Service: i, Implementation: t)));

        foreach (var (service, implementation) in handlers)
            services.AddScoped(service, implementation);

        return services;
    }
}
