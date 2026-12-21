using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/permissions")]
public class PermissionManagementController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet("roles")]
    [HasPermission("PERMISSION_MANAGEMENT", PermissionAction.View)]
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

    [HttpGet("roles/{roleId:int}")]
    [HasPermission("PERMISSION_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetMatrix(int roleId)
    {
        try
        {
            return Ok(await repository.GetPermissionsAsync(roleId));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPost("roles/{roleId:int}/menus/{menuId:int}")]
    [HasPermission("PERMISSION_MANAGEMENT", PermissionAction.New)]
    public async Task<IActionResult> Create(int roleId, int menuId, UpdatePermissionRequest request)
    {
        try
        {
            await repository.SavePermissionAsync(roleId, menuId, request, ActorId, create: true);
            return StatusCode(StatusCodes.Status201Created);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("roles/{roleId:int}/menus/{menuId:int}")]
    [HasPermission("PERMISSION_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int roleId, int menuId, UpdatePermissionRequest request)
    {
        try
        {
            await repository.SavePermissionAsync(roleId, menuId, request, ActorId, create: false);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
