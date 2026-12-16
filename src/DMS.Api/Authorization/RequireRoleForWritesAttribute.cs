using DMS.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DMS.Api.Authorization;

/// <summary>
/// Applies a role policy to POST, PUT, PATCH and DELETE only. Lookups and searches on the same
/// controller stay open to every signed-in user because other screens read them.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class RequireRoleForWritesAttribute : Attribute, IAsyncAuthorizationFilter
{
    private static readonly HashSet<string> WriteMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Post,
        HttpMethods.Put,
        HttpMethods.Patch,
        HttpMethods.Delete
    };

    public RequireRoleForWritesAttribute(string policyName)
    {
        PolicyName = policyName;
    }

    public string PolicyName { get; }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (!WriteMethods.Contains(context.HttpContext.Request.Method)) return;

        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true) return;

        var authorization = context.HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
        var result = await authorization.AuthorizeAsync(user, PolicyName);
        if (result.Succeeded) return;

        context.Result = new ObjectResult(ApiResponse<object?>.Fail(
            "Your role does not have permission to change this setup.",
            null,
            context.HttpContext.TraceIdentifier))
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }
}
