using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.SedeCarreras;

namespace Vidauniversitaria.Api.Services.SedeCarreras;

/// <summary>
/// Gestiona la relación sede-carrera ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class SedeCarreraService : ISedeCarreraService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public SedeCarreraService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene las relaciones; los filtros nulos se ignoran.
    /// </summary>
    public async Task<List<SedeCarreraRespuestaDto>> ConsultarAsync(
        int? idSede,
        int? idCarrera,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<SedeCarreraRespuestaDto>(
                $"EXEC VidaU.sp_Sede_Carrera_Consultar @idSede = {idSede}, @idCarrera = {idCarrera}")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    public async Task<SedeCarreraRespuestaDto> ConsultarPorIdAsync(
        int idSede,
        int idCarrera,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<SedeCarreraRespuestaDto>(
                $"EXEC VidaU.sp_Sede_Carrera_ConsultarPorId @idSede = {idSede}, @idCarrera = {idCarrera}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea la relación. El procedimiento no devuelve filas, por eso se usa ExecuteSqlInterpolatedAsync.
    /// </summary>
    public async Task CrearAsync(
        SedeCarreraCrearDto relacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Sede_Carrera_Agregar @idSede = {relacion.IdSede}, @idCarrera = {relacion.IdCarrera}",
            cancellationToken);
    }

    /// <summary>
    /// Cambia la relación actual (ruta) por los nuevos valores (cuerpo).
    /// </summary>
    public async Task ActualizarAsync(
        int idSede,
        int idCarrera,
        SedeCarreraActualizarDto relacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Sede_Carrera_Actualizar @idSedeAnterior = {idSede}, @idCarreraAnterior = {idCarrera}, @idSedeNueva = {relacion.IdSede}, @idCarreraNueva = {relacion.IdCarrera}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina la relación por sus dos identificadores.
    /// </summary>
    public async Task EliminarAsync(
        int idSede,
        int idCarrera,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Sede_Carrera_Eliminar @idSede = {idSede}, @idCarrera = {idCarrera}",
            cancellationToken);
    }
}