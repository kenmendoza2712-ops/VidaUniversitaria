using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace Vidauniversitaria.Api.Data;

/// <summary>
/// Convierte el error SQL 50002, usado cuando un registro no existe,
/// en una respuesta HTTP 404 sin exponer detalles internos de SQL Server.
/// </summary>
public sealed class SqlExceptionHandler(
    ILogger<SqlExceptionHandler> logger) : IExceptionHandler
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Maneja únicamente el error SQL definido para registros inexistentes.
    /// Los demás errores continúan por el flujo normal de excepciones.
    /// </summary>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var sqlException = BuscarSqlException(exception);

        if (sqlException?.Number != 50002)
        {
            return false;
        }

        logger.LogInformation(
            "La consulta no encontró el registro solicitado en {Ruta}.",
            httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
        httpContext.Response.ContentType = "application/problem+json";
        var problema = new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Registro no encontrado",
            Detail = "No existe un registro con el identificador proporcionado.",
            Instance = httpContext.Request.Path
        };

        await JsonSerializer.SerializeAsync(
            httpContext.Response.Body,
            problema,
            JsonOptions,
            cancellationToken);

        return true;
    }

    private static SqlException? BuscarSqlException(Exception exception)
    {
        for (Exception? actual = exception; actual is not null; actual = actual.InnerException)
        {
            if (actual is SqlException sqlException)
            {
                return sqlException;
            }
        }

        return null;
    }
}
