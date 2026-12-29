using Cuentia.Shared.Responses;
using Cuentia.Domain.Exceptions;
using Cuentia.Shared.Resources;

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
    /// El cliente recibe el texto en su idioma; el log, el mensaje en inglés.
    /// </summary>
    private Task HandleExceptionAsync(HttpContext http, Exception ex)
    {
        var (statusCode, message) = ex switch
        {
            BadRequestException x => (400, x.Text),
            ForbiddenException x => (403, x.Text),
            NotFoundException x => (404, x.Text),
            DbUpdateConcurrencyException
                => (409, Texts.ConcurrencyConflict),
            // 547: restricción de clave foránea
            DbUpdateException { InnerException: SqlException { Number: 547 } }
                => (400, Texts.RelatedData),
            // 2601 y 2627: índice o restricción única
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } }
                => (400, Texts.DuplicateData),
            _ => (500, Texts.UnexpectedError)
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
