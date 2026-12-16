using FluentValidation;
using FluentValidation.Results;
using DMS.Application.Common.Crud;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using ValidationException = DMS.Application.Common.Exceptions.ValidationException;

namespace DMS.Application.Common.Behaviours;

/// <summary>
/// Runs FluentValidation for the request itself and, for the generic CRUD commands,
/// for the wrapped payload (<c>PatientCreateRequest</c> etc.) as well.
/// </summary>
public class ValidationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    private readonly IServiceProvider _serviceProvider;

    public ValidationBehaviour(IEnumerable<IValidator<TRequest>> validators, IServiceProvider serviceProvider)
    {
        _validators = validators;
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var failures = new List<ValidationFailure>();

        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            failures.AddRange(results.SelectMany(r => r.Errors).Where(f => f is not null));
        }

        if (request is IPayloadCommand payloadCommand && payloadCommand.Payload is not null)
        {
            failures.AddRange(await ValidatePayloadAsync(payloadCommand.Payload, cancellationToken));
        }

        if (failures.Count != 0)
        {
            throw new ValidationException(failures
                .GroupBy(f => f.PropertyName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).Distinct().ToArray()));
        }

        return await next();
    }

    private async Task<IEnumerable<ValidationFailure>> ValidatePayloadAsync(object payload, CancellationToken cancellationToken)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(payload.GetType());
        var validators = _serviceProvider.GetServices(validatorType).OfType<IValidator>().ToList();
        if (validators.Count == 0)
        {
            return Array.Empty<ValidationFailure>();
        }

        var contextType = typeof(ValidationContext<>).MakeGenericType(payload.GetType());
        var context = (IValidationContext)Activator.CreateInstance(contextType, payload)!;

        var failures = new List<ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            failures.AddRange(result.Errors);
        }

        return failures;
    }
}
