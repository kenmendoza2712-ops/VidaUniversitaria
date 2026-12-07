using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.UniversidadProfesores;

namespace Vidauniversitaria.Api.Services.UniversidadProfesores;

/// <summary>
/// Gestiona la relación universidad-profesor ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class UniversidadProfesorService : IUniversidadProfesorService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public UniversidadProfesorService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene las relaciones; los filtros nulos se ignoran.
    /// </summary>
    public async Task<List<UniversidadProfesorRespuestaDto>> ConsultarAsync(
        int? idUniversidad,
        int? idProfesor,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<UniversidadProfesorRespuestaDto>(
                $"EXEC VidaU.sp_Universidad_Profesor_Consultar @idUniversidad = {idUniversidad}, @idProfesor = {idProfesor}")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    public async Task<UniversidadProfesorRespuestaDto> ConsultarPorIdAsync(
        int idUniversidad,
        int idProfesor,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<UniversidadProfesorRespuestaDto>(
                $"EXEC VidaU.sp_Universidad_Profesor_ConsultarPorId @idUniversidad = {idUniversidad}, @idProfesor = {idProfesor}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea la relación. El procedimiento no devuelve filas, por eso se usa ExecuteSqlInterpolatedAsync.
    /// </summary>
    public async Task CrearAsync(
        UniversidadProfesorCrearDto relacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Universidad_Profesor_Agregar @idUniversidad = {relacion.IdUniversidad}, @idProfesor = {relacion.IdProfesor}",
            cancellationToken);
    }

    /// <summary>
    /// Cambia la relación actual (ruta) por los nuevos valores (cuerpo).
    /// </summary>
    public async Task ActualizarAsync(
        int idUniversidad,
        int idProfesor,
        UniversidadProfesorActualizarDto relacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Universidad_Profesor_Actualizar @idUniversidadAnterior = {idUniversidad}, @idProfesorAnterior = {idProfesor}, @idUniversidadNueva = {relacion.IdUniversidad}, @idProfesorNuevo = {relacion.IdProfesor}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina la relación por sus dos identificadores.
    /// </summary>
    public async Task EliminarAsync(
        int idUniversidad,
        int idProfesor,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Universidad_Profesor_Eliminar @idUniversidad = {idUniversidad}, @idProfesor = {idProfesor}",
            cancellationToken);
    }
}