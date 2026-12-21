using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoryController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("CATEGORY_MASTER", PermissionAction.View)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await repository.GetRecordsAsync(LibraryModule.Category));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPost]
    [HasPermission("CATEGORY_MASTER", PermissionAction.New)]
    public async Task<IActionResult> Create(CategoryRequest request)
    {
        try
        {
            var id = await repository.SaveRecordAsync(LibraryModule.Category, null, request, ActorId);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("{id:int}")]
    [HasPermission("CATEGORY_MASTER", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, CategoryRequest request)
    {
        try
        {
            await repository.SaveRecordAsync(LibraryModule.Category, id, request, ActorId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

}
