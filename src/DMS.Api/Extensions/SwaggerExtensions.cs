using Microsoft.OpenApi.Models;

namespace DMS.Api.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddDmsSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "DentFlow DMS API",
                Version = "v1",
                Description = "DentFlow Dental Clinic Management System RESTful Web API. Built with Clean Architecture, EF Core, and uniform ApiResponse envelopes."
            });

            var scheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT Bearer token",
                Reference = new OpenApiReference { Id = "Bearer", Type = ReferenceType.SecurityScheme }
            };

            options.AddSecurityDefinition(scheme.Reference.Id, scheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement { [scheme] = Array.Empty<string>() });

            options.CustomOperationIds(description => description.ActionDescriptor is
                Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor controllerAction
                ? $"{controllerAction.ControllerName}_{controllerAction.ActionName}"
                : null);

            options.SupportNonNullableReferenceTypes();
        });

        return services;
    }
}
