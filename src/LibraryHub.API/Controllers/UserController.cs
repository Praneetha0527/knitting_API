using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/users")]
public class UserController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("USER_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await repository.GetRecordsAsync(LibraryModule.User));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPost]
    [HasPermission("USER_MANAGEMENT", PermissionAction.New)]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        try
        {
            var id = await repository.SaveRecordAsync(LibraryModule.User, null, request, ActorId);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("{id:int}")]
    [HasPermission("USER_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, UserRequest request)
    {
        try
        {
            await repository.SaveRecordAsync(LibraryModule.User, id, request, ActorId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpGet("roles")]
    [HasPermission("USER_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetRoles()
    {
        try
        {
            return Ok(await repository.GetRoleOptionsAsync());
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("{id:int}/roles")]
    [HasPermission("USER_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> AssignRoles(int id, AssignRolesRequest request)
    {
        try
        {
            await repository.AssignRolesAsync(id, request.RoleIds, ActorId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("{id:int}/password")]
    [HasPermission("USER_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
    {
        try
        {
            await repository.ResetPasswordAsync(id, request, ActorId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
