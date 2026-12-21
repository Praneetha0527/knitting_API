using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/members")]
public class MemberController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("MEMBER_MASTER", PermissionAction.View)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await repository.GetRecordsAsync(LibraryModule.Member));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPost]
    [HasPermission("MEMBER_MASTER", PermissionAction.New)]
    public async Task<IActionResult> Create(MemberRequest request)
    {
        try
        {
            var id = await repository.SaveRecordAsync(LibraryModule.Member, null, request, ActorId);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("{id:int}")]
    [HasPermission("MEMBER_MASTER", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, MemberRequest request)
    {
        try
        {
            await repository.SaveRecordAsync(LibraryModule.Member, id, request, ActorId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

}
