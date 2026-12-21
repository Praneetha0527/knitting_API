using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("AUTHOR_MASTER", PermissionAction.View)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await repository.GetRecordsAsync(LibraryModule.Author));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPost]
    [HasPermission("AUTHOR_MASTER", PermissionAction.New)]
    public async Task<IActionResult> Create(AuthorRequest request)
    {
        try
        {
            var id = await repository.SaveRecordAsync(LibraryModule.Author, null, request, ActorId);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("{id:int}")]
    [HasPermission("AUTHOR_MASTER", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, AuthorRequest request)
    {
        try
        {
            await repository.SaveRecordAsync(LibraryModule.Author, id, request, ActorId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

}
