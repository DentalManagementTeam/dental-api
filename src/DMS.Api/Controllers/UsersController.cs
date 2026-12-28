using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class UsersController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public UsersController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetUsers([FromQuery] string? branchId, CancellationToken ct)
    {
        var users = await _service.GetUsersAsync(branchId, ct);
        return Success(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(string id, CancellationToken ct)
    {
        var user = await _service.GetUserByIdAsync(id, ct);
        if (user == null)
            return NotFound(ApiResponse<UserDto>.Fail("User not found"));

        return Success(user);
    }
}
