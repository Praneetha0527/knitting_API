using System.IdentityModel.Tokens.Jwt;
using LibraryHub.API.Middleware;
using LibraryHub.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LibraryHub.API.Controllers;

public abstract class LibraryControllerBase : ControllerBase
{
    protected int ActorId
    {
        get
        {
            var value = User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            if (!int.TryParse(value, out var actorId) || actorId <= 0)
            {
                throw new AuthenticationException("Invalid user identity.");
            }

            return actorId;
        }
    }

    protected ObjectResult HandleException(Exception exception)
    {
        var (statusCode, message, shouldLog) = ExceptionMiddleware.MapException(exception);

        if (shouldLog)
        {
            var logger = HttpContext?.RequestServices
                .GetService<ILoggerFactory>()
                ?.CreateLogger(GetType());
            logger?.LogError(
                exception,
                "Unhandled exception in controller {Controller}.",
                GetType().Name);
        }

        return StatusCode(statusCode, new
        {
            success = false,
            statusCode,
            message
        });
    }
}
