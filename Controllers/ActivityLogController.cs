using LibraryHub.API.Authorization;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/activity-logs")]
public class ActivityLogController(
    ILibraryRepository repository, IPermissionService permissionService) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("ACTIVITY_LOGS", PermissionAction.View)]
    public async Task<IActionResult> GetAll(long? before)
    {
        try
        {
            var access = await permissionService.GetUserPermissionsAsync(ActorId);
            var codes = access.Permissions.Where(p => p.CanViewAudit).Select(p => p.MenuCode).ToArray();
            return Ok(await repository.GetAuditAsync(codes, before, null));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpGet("menus/{menuCode}")]
    [Authorize]
    public async Task<IActionResult> GetForMenu(string menuCode, long? before, int? recordId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(menuCode))
                return BadRequest(new { success = false, statusCode = StatusCodes.Status400BadRequest, message = "Menu code is required." });

            var code = menuCode.Trim().ToUpperInvariant();
            if (!await permissionService.HasPermissionAsync(ActorId, code, PermissionAction.ViewAudit))
                return Forbid();

            return Ok(await repository.GetAuditAsync([code], before, recordId));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
