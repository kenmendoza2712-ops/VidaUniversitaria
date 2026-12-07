using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Suscripciones;

namespace Vidauniversitaria.Api.Services.Suscripciones;

/// <summary>
/// Gestiona suscripciones ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class SuscripcionService : ISuscripcionService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public SuscripcionService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las suscripciones.
    /// </summary>
    public async Task<List<SuscripcionRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<SuscripcionRespuestaDto>(
                $"EXEC VidaU.sp_Suscripcion_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una suscripción por su identificador.
    /// </summary>
    public async Task<SuscripcionRespuestaDto> ConsultarPorIdAsync(
        int idSuscripcion,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<SuscripcionRespuestaDto>(
                $"EXEC VidaU.sp_Suscripcion_ConsultarPorId @idSuscripcion = {idSuscripcion}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una suscripción y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        SuscripcionCrearDto suscripcion,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<SuscripcionCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Suscripcion_Agregar @idUniversidad = {suscripcion.IdUniversidad}, @idPlan = {suscripcion.IdPlan}, @Estado = {suscripcion.Estado}, @FechaInicio = {suscripcion.FechaInicio}, @FechaFin = {suscripcion.FechaFin}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdSuscripcion;
    }

    /// <summary>
    /// Actualiza una suscripción existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idSuscripcion,
        SuscripcionActualizarDto suscripcion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Suscripcion_Actualizar @idSuscripcion = {idSuscripcion}, @idUniversidad = {suscripcion.IdUniversidad}, @idPlan = {suscripcion.IdPlan}, @Estado = {suscripcion.Estado}, @FechaInicio = {suscripcion.FechaInicio}, @FechaFin = {suscripcion.FechaFin}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una suscripción por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idSuscripcion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Suscripcion_Eliminar @idSuscripcion = {idSuscripcion}",
            cancellationToken);
    }
}