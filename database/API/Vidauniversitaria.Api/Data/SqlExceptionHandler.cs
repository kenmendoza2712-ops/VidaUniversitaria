using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace Vidauniversitaria.Api.Data;

/// <summary>
/// Convierte los errores de negocio conocidos de los procedimientos en
/// respuestas HTTP estables, sin exponer detalles internos de SQL Server.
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

        if (sqlException is null || !TryObtenerProblema(sqlException.Number, out var estado, out var titulo, out var detalle))
        {
            return false;
        }

        logger.LogInformation("El procedimiento devolvió el error SQL {Codigo} en {Ruta}.",
            sqlException.Number, httpContext.Request.Path);

        httpContext.Response.StatusCode = estado;
        httpContext.Response.ContentType = "application/problem+json";
        var problema = new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = detalle,
            Instance = httpContext.Request.Path
        };

        await JsonSerializer.SerializeAsync(
            httpContext.Response.Body,
            problema,
            JsonOptions,
            cancellationToken);

        return true;
    }

    private static bool TryObtenerProblema(int codigo, out int estado, out string titulo, out string detalle)
    {
        (estado, titulo, detalle) = codigo switch
        {
            50040 =>
                (StatusCodes.Status409Conflict, "Suscripción en conflicto", "El rango de fechas se traslapa con otra suscripción."),
            50001 or 50018 or 50023 =>
                (StatusCodes.Status409Conflict, "Registro en conflicto", "Ya existe un registro relacionado con los datos enviados."),
            50002 or 50013 =>
                (StatusCodes.Status404NotFound, "Registro no encontrado", "No existe el registro solicitado."),
            50003 =>
                (StatusCodes.Status409Conflict, "Operación en conflicto", "No se puede eliminar el registro porque tiene información relacionada."),
            50004 or 50005 or 50006 or 50007 or 50008 or 50009 or 50010 or 50011 or 50012 or
            50014 or 50015 or 50016 or 50017 or 50019 or 50020 or 50021 or 50022 or
            50024 or 50025 or 50026 or 50027 or 50028 or 50029 or 50032 or
            50035 or 50036 or 50037 =>
                (StatusCodes.Status400BadRequest, "Datos no válidos", "Revisa los datos enviados y las referencias indicadas."),
            50030 =>
                (StatusCodes.Status401Unauthorized, "Credenciales inválidas", "El correo o la contraseña no son correctos."),
            50031 =>
                (StatusCodes.Status429TooManyRequests, "Cuenta bloqueada temporalmente", "Se alcanzó el límite de intentos. Inténtalo más tarde."),
            50033 =>
                (StatusCodes.Status403Forbidden, "Sin permisos", "No tienes permisos para realizar esta operación."),
            _ => (0, string.Empty, string.Empty)
        };

        return estado != 0;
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
