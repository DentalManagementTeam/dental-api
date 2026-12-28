namespace DMS.Application.Common.Models;

public class ApiError
{
    public string Field { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public ApiError()
    {
    }

    public ApiError(string field, string message)
    {
        Field = field;
        Message = message;
    }
}

/// <summary>
/// Uniform envelope returned by every endpoint so the SPA has one response shape to handle.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }

    public string? Message { get; set; }

    public string? Error => Message;

    public T? Data { get; set; }

    public IReadOnlyList<ApiError>? Errors { get; set; }

    public string? TraceId { get; set; }

    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    public static ApiResponse<T> Fail(string message, IReadOnlyList<ApiError>? errors = null, string? traceId = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors,
        TraceId = traceId
    };
}

public static class ApiResponse
{
    public static ApiResponse<object?> Ok(string? message = null) => new()
    {
        Success = true,
        Message = message
    };
}
