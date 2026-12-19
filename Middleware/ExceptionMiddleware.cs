using Npgsql;
using LibraryHub.Application.Exceptions;
namespace LibraryHub.API.Middleware;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }
            await HandleExceptionAsync(context, ex);
        }
    }
    public static (int StatusCode, string Message, bool ShouldLog) MapException(
        Exception exception)
    {
        return exception switch
        {
            AuthenticationException => (
                StatusCodes.Status401Unauthorized,
                exception.Message,
                false),
            BusinessValidationException => (
                StatusCodes.Status400BadRequest,
                exception.Message,
                false),
            PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } => (
                StatusCodes.Status409Conflict,
                "A record with the same unique value already exists.",
                false),
            PostgresException { ConstraintName: "chk_book_issues_due_date" } => (
                StatusCodes.Status400BadRequest,
                "The due date cannot be earlier than the issue date.",
                false),
            PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation
                    or PostgresErrorCodes.CheckViolation
                    or PostgresErrorCodes.NotNullViolation
                    or PostgresErrorCodes.StringDataRightTruncation
            } => (
                StatusCodes.Status400BadRequest,
                "Check required values, field lengths and selected records.",
                false),
            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.",
                true)
        };
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var (statusCode, message, shouldLog) = MapException(exception);

        if (shouldLog)
        {
            _logger.LogError(
                exception,
                "Unhandled application exception.");
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new
        {
            success = false,
            statusCode,
            message
        });
    }
}