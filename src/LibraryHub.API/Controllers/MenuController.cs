using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/menus")]
public class MenuController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("MENU_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await repository.GetRecordsAsync(LibraryModule.Menu));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPost]
    [HasPermission("MENU_MANAGEMENT", PermissionAction.New)]
    public async Task<IActionResult> Create(MenuRequest request)
    {
        try
        {
            var id = await repository.SaveRecordAsync(LibraryModule.Menu, null, request, ActorId);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("{id:int}")]
    [HasPermission("MENU_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, MenuRequest request)
    {
        try
        {
            await repository.SaveRecordAsync(LibraryModule.Menu, id, request, ActorId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpGet("options")]
    [HasPermission("MENU_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetOptions()
    {
        try
        {
            return Ok(await repository.GetMenuOptionsAsync());
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
