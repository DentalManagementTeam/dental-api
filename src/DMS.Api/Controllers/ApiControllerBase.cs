using System.Security.Claims;
using DMS.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected string GetOperatorName()
    {
        return User.FindFirst("name")?.Value
            ?? User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.Identity?.Name
            ?? Request.Headers["x-operator-name"].FirstOrDefault()
            ?? "Unknown";
    }

    protected string GetAuthenticatedRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value
            ?? Request.Headers["x-user-role"].FirstOrDefault()
            ?? string.Empty;
    }

    protected string GetAuthenticatedUserKey()
    {
        return User.FindFirst("user_key")?.Value
            ?? Request.Headers["x-user-id"].FirstOrDefault()
            ?? string.Empty;
    }

    protected ActionResult<ApiResponse<T>> Success<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(T data, string? message = null) =>
        StatusCode(201, ApiResponse<T>.Ok(data, message ?? "Resource created successfully."));

    protected ActionResult<ApiResponse<T>> NotFoundResponse<T>(string message) =>
        NotFound(ApiResponse<T>.Fail(message));

    protected ActionResult<ApiResponse<T>> FailResponse<T>(string message, int statusCode = 400) =>
        StatusCode(statusCode, ApiResponse<T>.Fail(message));
}
