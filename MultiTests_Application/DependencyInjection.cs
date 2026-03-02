using Microsoft.Extensions.DependencyInjection;
using MultiTests_Application.Interfaces;
using System.Reflection;

namespace MultiTests_Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddDispatcherHandlers(AppDomain.CurrentDomain.GetAssemblies());
        return services;
    }
    public static IServiceCollection AddDispatcherHandlers(this IServiceCollection services, params Assembly[] assemblies)
    {
        var typeHandlers = new[]
        {
            typeof(IQueryHandler<,>),
            typeof(ICommandHandler<,>),
            typeof(ICommandHandler<>),
        };

        var types = assemblies.SelectMany(assembly => assembly.GetTypes())
            .Where(t => !t.IsInterface && !t.IsAbstract)
            .ToList();

        foreach (var type in types)
        {
            var interfaces = type.GetInterfaces()
                .Where(i => typeHandlers.Any(h => h.IsGenericTypeDefinition && i.IsGenericType && i.GetGenericTypeDefinition() == h));

            foreach(var _interface in interfaces)
            {
                services.AddScoped(_interface, type);
            }
        }
            return services;
    }
}
