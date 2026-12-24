using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SplitMate.Api.Exceptions;

namespace SplitMate.Api.Middleware;

// Wraps every request, so controllers and services do not need their own try/catch.
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var (status, message) = ToResponse(ex);

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = status, Title = message },
                options: null,
                contentType: "application/problem+json");
        }
    }

    private static (int Status, string Message) ToResponse(Exception ex) => ex switch
    {
        BadRequestException => (StatusCodes.Status400BadRequest, ex.Message),
        UnauthorizedException => (StatusCodes.Status401Unauthorized, ex.Message),
        ForbiddenException => (StatusCodes.Status403Forbidden, ex.Message),
        NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
        ConflictException => (StatusCodes.Status409Conflict, ex.Message),

        // 2601 and 2627 are SQL Server's "duplicate key" errors, e.g. two identical requests at the same moment.
        DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } =>
            (StatusCodes.Status409Conflict, "This record already exists."),

        // Never send internal details to the client. The full error is in the log.
        _ => (StatusCodes.Status500InternalServerError, "Something went wrong. Please try again.")
    };
}
