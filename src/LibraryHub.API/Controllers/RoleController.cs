using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/roles")]
public class RoleController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("ROLE_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await repository.GetRecordsAsync(LibraryModule.Role));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPost]
    [HasPermission("ROLE_MANAGEMENT", PermissionAction.New)]
    public async Task<IActionResult> Create(RoleRequest request)
    {
        try
        {
            var id = await repository.SaveRecordAsync(LibraryModule.Role, null, request, ActorId);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("{id:int}")]
    [HasPermission("ROLE_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, RoleRequest request)
    {
        try
        {
            await repository.SaveRecordAsync(LibraryModule.Role, id, request, ActorId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

}
