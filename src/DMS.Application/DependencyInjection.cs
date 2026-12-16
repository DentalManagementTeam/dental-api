using System.Reflection;
using FluentValidation;
using DMS.Application.Common.Behaviours;
using DMS.Application.Common.Crud;
using DMS.Application.Common.Mappings;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DMS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddOpenBehavior(typeof(UnhandledExceptionBehaviour<,>));
            configuration.AddOpenBehavior(typeof(LoggingBehaviour<,>));
            configuration.AddOpenBehavior(typeof(ValidationBehaviour<,>));
            configuration.AddOpenBehavior(typeof(PerformanceBehaviour<,>));
        });

        services.AddScoped(typeof(CrudContext<>));
        services.AddCrudExtensions(assembly);

        return services;
    }
}
