using LibraryHub.API.Authorization;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("DASHBOARD", PermissionAction.View)]
    public async Task<IActionResult> Get()
    {
        try
        {
            return Ok(await repository.GetDashboardAsync());
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
