using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace DMS.Application.Common.Crud;

public static class CrudRegistrationExtensions
{
    /// <summary>
    /// Registers every <see cref="ICrudHooks{TEntity}"/> and <see cref="IEntityIncludes{TEntity}"/>
    /// in the assembly, so adding entity-specific behaviour means adding a class and nothing else.
    /// The CRUD handlers themselves need no registration here: each one is a concrete class picked
    /// up by the MediatR assembly scan.
    /// </summary>
    public static IServiceCollection AddCrudExtensions(this IServiceCollection services, Assembly assembly)
    {
        var extensionPoints = new[] { typeof(ICrudHooks<>), typeof(IEntityIncludes<>) };

        var implementations = assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsClass: true, IsGenericTypeDefinition: false });

        foreach (var implementation in implementations)
        {
            var serviceTypes = implementation.GetInterfaces()
                .Where(i => i.IsGenericType && extensionPoints.Contains(i.GetGenericTypeDefinition()));

            foreach (var serviceType in serviceTypes)
            {
                services.AddScoped(serviceType, implementation);
            }
        }

        return services;
    }
}
