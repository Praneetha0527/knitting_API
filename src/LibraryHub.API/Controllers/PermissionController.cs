using System.IdentityModel.Tokens.Jwt;
using LibraryHub.Application.DTOs.Permissions;
using LibraryHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/permissions")]
[Authorize]
public class PermissionController : LibraryControllerBase
{
    private readonly IPermissionService
        _permissionService;

    public PermissionController(
        IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    private Task<UserPermissionsDto> AccessAsync() =>
        _permissionService.GetUserPermissionsAsync(ActorId);

    [HttpGet("menus")]
    public async Task<IActionResult> Menus()
    {
        try
        {
            return Ok((await AccessAsync()).Menus.Select(m => new { m.MenuId, m.MenuCode, m.MenuName }));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpGet("menus/{menuId:int}/submenus")]
    public async Task<IActionResult> Submenus(int menuId)
    {
        try
        {
            var parent = (await AccessAsync()).Menus.FirstOrDefault(m => m.MenuId == menuId);
            if (parent is null) return Forbid();
            return Ok(parent.Children.Select(m => new { m.MenuId, m.MenuCode, m.MenuName }));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpGet("submenus/{id:int}/actions")]
    public async Task<IActionResult> Actions(int id)
    {
        try
        {
            var access = await AccessAsync();
            if (access.Menus.Any(m => m.MenuId == id)) return Forbid();
            var item = access.Permissions.FirstOrDefault(m => m.MenuId == id);
            if (item is null) return Forbid();
            return Ok(item);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserPermissionsDto>>
        GetMyPermissions()
    {
        try
        {
            var userIdClaim = User
                .FindFirst(JwtRegisteredClaimNames.Sub)?
                .Value;

            if (!int.TryParse(
                userIdClaim,
                out var userId) ||
                userId <= 0)
            {
                return Unauthorized();
            }

            var response = await _permissionService
                .GetUserPermissionsAsync(userId);

            return Ok(response);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}