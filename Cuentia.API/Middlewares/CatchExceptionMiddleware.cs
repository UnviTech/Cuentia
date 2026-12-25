using Cuentia.Application.Responses;
using Cuentia.Domain.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Cuentia.API.Middlewares;

public class CatchExceptionMiddleware
{
    private readonly RequestDelegate _request;
    private readonly ILogger<CatchExceptionMiddleware> _logger;

    public CatchExceptionMiddleware(RequestDelegate request, ILogger<CatchExceptionMiddleware> logger)
    {
        _request = request;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext http)
    {
        try
        {
            await _request(http);
        }
        catch (Exception ex)
        {
            // si la respuesta ya se ha empezado a enviar no se puede modificar
            if (http.Response.HasStarted)
                throw;

            await HandleExceptionAsync(http, ex);
        }
    }

    /// <summary>
    /// Convierte una excepción en una respuesta JSON.
    /// Los errores inesperados se registran completos, pero al cliente solo se le envía un mensaje genérico
    /// para no exponer detalles internos (SQL, servidor, etc.).
    /// </summary>
    private Task HandleExceptionAsync(HttpContext http, Exception ex)
    {
        var (statusCode, message) = ex switch
        {
            BadRequestException => (400, ex.Message),
            ForbiddenException => (403, ex.Message),
            NotFoundException => (404, ex.Message),
            DbUpdateConcurrencyException
                => (409, "The resource was modified by another request. Reload it and try again."),
            // 547: restricción de clave foránea
            DbUpdateException { InnerException: SqlException { Number: 547 } }
                => (400, "The operation is not allowed because the resource is related to other data."),
            // 2601 y 2627: índice o restricción única
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } }
                => (400, "A resource with the same data already exists."),
            _ => (500, "An unexpected error occurred.")
        };

        if (statusCode == 500)
            _logger.LogError(ex, "Unhandled exception processing {Method} {Path}", http.Request.Method, http.Request.Path);
        else
            _logger.LogWarning("Request rejected with status {StatusCode}: {Message}", statusCode, ex.Message);

        http.Response.StatusCode = statusCode;
        // WriteAsJsonAsync usa camelCase, igual que el resto de la API
        return http.Response.WriteAsJsonAsync(new CatchExceptionResponse(statusCode, message));
    }
}
