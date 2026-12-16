using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using ValidationException = DMS.Application.Common.Exceptions.ValidationException;

namespace DMS.Api.Filters;

/// <summary>
/// Runs every FluentValidation validator registered for a bound action argument.
/// Controllers call services directly rather than through MediatR, so ValidationBehaviour never sees these DTOs.
/// </summary>
public sealed class RequestValidationFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _services;

    public RequestValidationFilter(IServiceProvider services)
    {
        _services = services;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var failures = new List<FluentValidation.Results.ValidationFailure>();

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null) continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            foreach (var validator in _services.GetServices(validatorType).OfType<IValidator>())
            {
                var validationContext = new ValidationContext<object>(argument);
                var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);
                failures.AddRange(result.Errors);
            }
        }

        if (failures.Count > 0)
        {
            throw new ValidationException(failures
                .GroupBy(failure => failure.PropertyName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).Distinct().ToArray()));
        }

        await next();
    }
}
