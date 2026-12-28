using System.Security.Claims;

namespace DMS.Api.Middleware;

/// <summary>
/// Replaces client-supplied identity headers with the values from the validated JWT.
/// Controllers that still read x-user-role then see the signed-in role, not a spoofed one.
/// </summary>
public class AuthenticatedIdentityMiddleware
{
    private static readonly string[] IdentityHeaders =
    {
        "x-user-role",
        "x-user-id",
        "x-user-name",
        "x-operator-name",
        "x-operator"
    };

    private readonly RequestDelegate _next;

    public AuthenticatedIdentityMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        foreach (var header in IdentityHeaders)
        {
            context.Request.Headers.Remove(header);
        }

        var user = context.User;
        if (user.Identity?.IsAuthenticated == true)
        {
            var role = user.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            var name = user.FindFirst("name")?.Value
                ?? user.FindFirst(ClaimTypes.Name)?.Value
                ?? user.Identity?.Name
                ?? string.Empty;
            var key = user.FindFirst("user_key")?.Value ?? string.Empty;

            context.Request.Headers["x-user-role"] = role;
            context.Request.Headers["x-user-id"] = key;
            context.Request.Headers["x-user-name"] = name;
            context.Request.Headers["x-operator-name"] = name;
        }

        await _next(context);
    }
}
