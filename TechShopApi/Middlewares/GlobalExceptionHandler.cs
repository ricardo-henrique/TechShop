using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using TechShopApi.Exceptions;

namespace TechShopApi.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

        var (statusCode, title, detail) = MapException(exception);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title, string Detail) MapException(Exception exception)
    {
        return exception switch
        {
            // 1. Custom domain exceptions
            AppException appEx =>
                (appEx.StatusCode, appEx.Title, appEx.Message),

            // 2. Pomelo / MySqlConnector database constraint errors
            DbUpdateException dbEx when dbEx.InnerException is MySqlException { Number: 1062 } =>
                (StatusCodes.Status409Conflict, "Duplicate Entry", "A record with the same unique value already exists."),

            DbUpdateException dbEx when dbEx.InnerException is MySqlException { Number: 1452 } =>
                (StatusCodes.Status400BadRequest, "Invalid Reference", "The referenced parent record does not exist."),

            // 3. Fallback for unexpected errors
            _ =>
                (StatusCodes.Status500InternalServerError, "Internal Server Error", "An unexpected error occurred.")
        };
    }
}
