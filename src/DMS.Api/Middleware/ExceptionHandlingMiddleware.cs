using System.Net;
using System.Text.Json;
using DMS.Application.Common.Exceptions;
using DMS.Application.Common.Interfaces;
using DMS.Application.Common.Models;

namespace DMS.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IErrorLogService errorLogService)
    {
        var correlationId = context.TraceIdentifier;
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleAsync(context, exception, correlationId, errorLogService);
        }
    }

    private async Task HandleAsync(
        HttpContext context,
        Exception exception,
        string correlationId,
        IErrorLogService errorLogService)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException validation => (
                (int)HttpStatusCode.BadRequest,
                ValidationSummary(validation),
                validation.Errors.Select(e => new ApiError(e.Key, string.Join("; ", e.Value))).ToList()),

            NotFoundException notFound => (
                (int)HttpStatusCode.NotFound,
                notFound.Message,
                null),

            ConflictException conflict => (
                (int)HttpStatusCode.Conflict,
                conflict.Message,
                null),

            BusinessRuleException businessRule => (
                (int)HttpStatusCode.UnprocessableEntity,
                businessRule.Message,
                null),

            ForbiddenAccessException forbidden => (
                (int)HttpStatusCode.Forbidden,
                forbidden.Message,
                null),

            UnauthorizedException unauthenticated => (
                (int)HttpStatusCode.Unauthorized,
                unauthenticated.Message,
                null),

            UnauthorizedAccessException unauthorized => (
                (int)HttpStatusCode.Unauthorized,
                unauthorized.Message,
                null),

            KeyNotFoundException when IsRaisedByApplicationCode(exception) => (
                (int)HttpStatusCode.NotFound,
                exception.Message,
                null),

            InvalidOperationException or ArgumentException when IsRaisedByApplicationCode(exception) => (
                (int)HttpStatusCode.BadRequest,
                exception.Message,
                null),

            _ => (
                (int)HttpStatusCode.InternalServerError,
                "An unexpected server error occurred.",
                null)
        };

        if (statusCode >= 500)
        {
            try
            {
                await errorLogService.LogAsync(exception, new ErrorLogContext
                {
                    CorrelationId = correlationId,
                    StatusCode = statusCode,
                    RequestMethod = context.Request.Method,
                    RequestPath = context.Request.Path.Value,
                    QueryString = context.Request.QueryString.Value
                }, context.RequestAborted);
            }
            catch (Exception logFailure)
            {
                _logger.LogError(logFailure, "Error log sink failed for {CorrelationId}", correlationId);
            }
        }
        else
        {
            _logger.LogWarning(
                "Request error {StatusCode} {Method} {Path} correlation {CorrelationId}: {ErrorMessage}",
                statusCode,
                context.Request.Method,
                context.Request.Path.Value,
                correlationId,
                exception.Message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var envelope = ApiResponse<object?>.Fail(
            message,
            errors,
            correlationId);

        await context.Response.WriteAsync(JsonSerializer.Serialize(envelope, SerializerOptions));
    }

    private static string ValidationSummary(ValidationException validation)
    {
        var messages = validation.Errors.Values
            .SelectMany(values => values)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct()
            .ToList();
        return messages.Count == 0 ? validation.Message : string.Join(" ", messages);
    }

    // Framework and driver exceptions of the same types can carry SQL or connection details, so only
    // messages thrown from DMS code are returned to the client.
    private static bool IsRaisedByApplicationCode(Exception exception) =>
        exception.TargetSite?.DeclaringType?.FullName?.StartsWith("DMS.", StringComparison.Ordinal) == true;
}
